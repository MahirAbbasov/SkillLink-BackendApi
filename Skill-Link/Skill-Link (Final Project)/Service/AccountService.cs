using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Service.DTOs.Account;
using Service.Helpers.Enums;
using Skill_Link__Final_Project_.DTOs.Account;
using Skill_Link__Final_Project_.DTOs.Admin;
using Skill_Link__Final_Project_.Helper;
using Skill_Link__Final_Project_.Helper.Responses;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service.Interfaces;
using Skill_Link__Final_Project_Hubs;
using System;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Skill_Link__Final_Project_.Service
{
    public class AccountService : IAccountService
    {
        private readonly string _adminEmail = "mahir_abbasov_2018@mail.ru";
        private readonly AppDbContext _ctx;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JWTSetting _jwt;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IEmailService _emailService;
        private readonly S3Service _amazonS3;
        private readonly ClientSettings _clientSettings;
        private readonly IHubContext<NotificationHub> _hubContext;



        public AccountService(UserManager<AppUser> userManager,
                              RoleManager<IdentityRole> roleManager,
                              IOptions<JWTSetting> options,
                              AppDbContext context,
                              IHttpContextAccessor httpContextAccessor,
                              IEmailService emailService,
                              S3Service amazonS3,
                              IOptions<ClientSettings> option,
                              IHubContext<NotificationHub> hubContext)
        {
            _ctx = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _jwt = options.Value;
            _contextAccessor = httpContextAccessor;
            _emailService = emailService;
            _amazonS3 = amazonS3;
            _clientSettings = option.Value;
            _hubContext = hubContext;
        }

        public async Task CreateRoleAsync()
        {
            foreach (var item in Enum.GetValues(typeof(Roles)))
            {
                if (!await _roleManager.RoleExistsAsync(item.ToString()))
                {
                    await _roleManager.CreateAsync(new IdentityRole { Name = item.ToString() });
                }
            }
        }

        public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
        {
            List<RoleDto> roles = [];
            var dbRoles = await _roleManager.Roles.ToListAsync();
            foreach (var item in dbRoles)
            {
                var users = await _userManager.GetUsersInRoleAsync(item.ToString());
                roles.Add(new RoleDto
                {
                    Name = item.Name,
                    Users = users.Select(m => new UserDto { Email = m.Email, UserName = m.UserName, FullName = m.FullName }).ToArray()
                });
            }
            return roles;
        }
        public async Task<IEnumerable<GetRolesForAdd>> GetRolesForAdd()
        {
            var roles = await _roleManager.Roles.Select(r=>new GetRolesForAdd
            {
                Id = r.Id,
                Name = r.Name,
            }).ToListAsync();
            return roles;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            List<UserDto> users = [];
            var dbUsers = await _userManager.Users.ToListAsync();
            foreach (var user in dbUsers)
            {
                var userRoles = await _userManager.GetRolesAsync(user);
                users.Add(new UserDto
                {
                    FullName = user.FullName,
                    UserName = user.UserName,
                    Email = user.Email,
                    Roles = userRoles.ToArray(),

                });
            }
            return users;
        }

        public async Task<LoginResponse> LoginAsync(LoginDto model)
        {
            AppUser? user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                user = await _userManager.FindByNameAsync(model.Email);
            }
            if (user is null) return new LoginResponse { ErrorMessage = "User NotFound", Token = null, Success = false };

            bool result = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!result) return new LoginResponse { ErrorMessage = "User NotFound", Success = false, Token = null };
            if (!user.EmailConfirmed) return new LoginResponse { ErrorMessage = "Please confirm your email address before signing in", Success = false, Token = null };
            if (user.IsBanned)
            {
                return new LoginResponse { ErrorMessage = $"You are banned until  {user.EndBanTime.ToString()}", Success = false, Token = null };
            }
            var roles = await _userManager.GetRolesAsync(user);
            string token = GenerateJwtToken(user.FullName, user.Id, roles.ToList());
            bool hasSpecialization=user.SpecializationId != null;
           
            
            return new LoginResponse { ErrorMessage = null, Success = true, Token = token,HasSpecialization=hasSpecialization };
        }
        private string DetermineUI(List<string> roles)
        {
            if (roles.Contains("Admin")) return "Admin";
            if (roles.Contains("SuperAdmin")) return "Admin";

            return "Member";
        }
        private string GenerateJwtToken(string fullName, string userId, List<string> roles)
        {
            string ui = DetermineUI(roles);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, fullName),
                new Claim("ui", ui)
            };

            roles.ForEach(role =>
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            });

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddDays(Convert.ToDouble(_jwt.ExpireDays));

            var token = new JwtSecurityToken(
                _jwt.Issuer,
                _jwt.Issuer,
                claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        public async Task<RegisterResponse> RegisterAsync(RegisterDto model)
        {
            AppUser user = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FullName = model.FullName,
            };


            IdentityResult newUser = await _userManager.CreateAsync(user, model.Password);



            if (!newUser.Succeeded)
            {
                IdentityResult errUser = await _userManager.DeleteAsync(user);
                return new RegisterResponse { Success = false, Errors = newUser.Errors.Select(m => m.Description).ToArray() };
            }
            await _userManager.AddToRoleAsync(user, Roles.Member.ToString());
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);
            var request = _contextAccessor.HttpContext.Request;
            var baseUrl = "https://app-skilllink.netlify.app";
            var confirmLink = $"{baseUrl}/confirm-email?userId={user.Id}&token={encodedToken}"; ;
            var htmlBody = $@"
               <!DOCTYPE html>
                  <html>
                  <head><meta charset='UTF-8'></head>
                  <body style='font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px;'>
                    <div style='max-width: 600px; margin: auto; background: #fff; padding: 30px; border-radius: 10px; box-shadow: 0 0 10px rgba(0,0,0,0.1); text-align: center;'>
                 
                      <img src='https://skill-link-1999.s3.eu-central-1.amazonaws.com/SkillLink.png' alt='SkillLink Logo' style='height: 130px; margin-bottom: 20px;' />
                 
                      <h2 style='color: #333;'>Welcome to SkillLink!</h2>
                      <p style='font-size: 16px; color: #555;'>
                        Thank you for signing up. Please confirm your email address by clicking the button below:
                      </p>
                 
                      <div style='margin: 30px 0;'>
                        <a href='{confirmLink}' style='background-color: #4A90E2; color: white; padding: 12px 25px; text-decoration: none; border-radius: 5px; font-weight: bold; display: inline-block;'>Confirm Email</a>
                      </div>
                 
                      <hr style='margin: 30px 0;'>
                      <p style='font-size: 12px; color: #ccc;'>© 2025 Lynoro. All rights reserved.</p>
                    </div>
                  </body>
                  </html>";
            await _emailService.SendEmailAsync(user.Email, "Confirm Email", htmlBody);
            return new RegisterResponse { Success = true, Errors = null };
        }


        public async Task<ResponseInfo> AddRoleToUserAsync(AddOrDeleteRoleDto data)
        {
            var userId = _contextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = _contextAccessor.HttpContext?.User?.Identity?.Name ?? "";
            var existUser = await _userManager.FindByIdAsync(data.Id);
            if (existUser is null) return new ResponseInfo { Message = "User NotFound" };
            bool existRole = await _roleManager.RoleExistsAsync(data.Role);
            if (!existRole) return new ResponseInfo { Message = "This Role Not Exist" };
            bool existUserRole = await _userManager.IsInRoleAsync(existUser, data.Role);
            if (existUserRole) return new ResponseInfo { Message = "This Role is Already Available" };
            await _userManager.AddToRoleAsync(existUser, data.Role);
            return new ResponseInfo { IsSuccess = true, Message = "Added Role To User" };
        }

        public async Task<ResponseInfo> DeleteRoleFromUserAsync(AddOrDeleteRoleDto data)
        {
            var userId = _contextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = _contextAccessor.HttpContext?.User?.Identity?.Name ?? "";

            var existUser = await _userManager.FindByIdAsync(data.Id);
            if (existUser == null)
            {
                Log.Warning("DeleteRole: User with Id {UserId} not found", data.Id);
                return new ResponseInfo { Message = "User NotFound" };
            }

            bool existRole = await _roleManager.RoleExistsAsync(data.Role);
            if (!existRole)
            {
                Log.Warning("DeleteRole: Role {Role} does not exist", data.Role);
                return new ResponseInfo { Message = "This Role Not Exist" };
            }

            bool existUserRole = await _userManager.IsInRoleAsync(existUser, data.Role);
            if (!existUserRole)
            {
                Log.Warning("DeleteRole: User {UserId} does not have role {Role}", data.Id, data.Role);
                return new ResponseInfo { Message = "User does not have this role" };
            }

            var roles = await _userManager.GetRolesAsync(existUser);

            if (roles.Count() > 1)
            {
                await _userManager.RemoveFromRoleAsync(existUser, data.Role);
                return new ResponseInfo { IsSuccess = true, Message = "Role Deleted from User" };
            }
            if (roles.Count() == 1 && roles.Contains("Member"))
            {
                Log.Warning("DeleteRole: Attempt to delete the only 'Member' role from user {UserId}", data.Id);
                return new ResponseInfo { Message = "You cannot delete this role" };
            }
            else
            {
                await _userManager.RemoveFromRoleAsync(existUser, data.Role);
                await _userManager.AddToRoleAsync(existUser, "Member");
                return new ResponseInfo { IsSuccess = true, Message = "This role has been deleted and the Member Role has been added" };
            }
        }


    public async Task<bool> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;
            if (token == null) return false;
            var decodeToken = Uri.UnescapeDataString(token);
            var result = await _userManager.ConfirmEmailAsync(user, decodeToken);
            return result.Succeeded;
        }

        public async Task<AppUserDto> GetUserLoginInfo()
        {
            string userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.Users.FirstOrDefaultAsync(m=>m.Id==userId);
            return new AppUserDto
            {
                FullName = user.FullName,
                ImageUrl = user.ImageUrl,
                Email = user.Email
            };
        }

        public async Task UpdateUserSpecialization(int specializationId)
        {
           
            string userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user =await _userManager.FindByIdAsync(userId);
            user.SpecializationId = specializationId;
            await _userManager.UpdateAsync(user);
          
        }

        public async Task<UserDetailDto> GetUserProfil(string id)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existUser = await _userManager.FindByIdAsync(id);
            if (existUser == null) throw new Exception("User notfound");
            var data = await _userManager.Users.Include(u => u.Followers).Include(u => u.Following).Include(u=>u.Specialization).Include(u => u.Posts).FirstOrDefaultAsync(u => u.Id == id);
            UserDetailDto user = new()
            {
                Id = id,
                FollowerCount = data.Followers.Count(),
                FollwingCount = data.Following.Count(),
                FullName = data.FullName,
                ImageUrl = data.ImageUrl,
                Specialization = data.Specialization.Name,
                PostCount = data.Posts.Count(),
                Follow = data.Followers.Any(m => m.FollowerId == userId && m.FollowedId == id)
            };
            return user;
        }

        public async Task UserUpdate(UpdateUserDto dto)
        {
            var userId = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (userId == null)
                throw new Exception("User not authenticated");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new Exception("User not found");
            if (dto.SpecializationId is not null)
            {
                user.SpecializationId = dto.SpecializationId;
            }
            user.FullName = dto.FullName;

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                var mediUrl = new DeletedMedia
                {
                    MediaUrl = user.ImageUrl
                };
                await _ctx.DeletedMedias.AddAsync(mediUrl);
                
               var imageUrl=await _amazonS3.UploadFileAsync(dto.ImageFile);
                user.ImageUrl = imageUrl;
            }

            var result = await _userManager.UpdateAsync(user);
            await _ctx.SaveChangesAsync();

            if (!result.Succeeded)
            {
                throw new Exception("User update failed");
            }
        }

        public async Task<MyProfileinfoDto> GetMyProfile()
        {
            var userId = _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var data=await _userManager.Users.Include(u=>u.Specialization).Include(u=>u.Posts).Include(u=>u.Following).Include(u => u.Followers).FirstOrDefaultAsync(u=>u.Id==userId);
            return new MyProfileinfoDto
            {
                FullName = data.FullName,
                Specialzation = data.Specialization?.Name,
                ImageUrl = data.ImageUrl,
                PostCount = data.Posts.Count(),
                FollowerCount = data.Followers.Count(),
                FollowingCount = data.Following.Count(),
            };
        }

        public async Task<SuggestUserPaginate> GetAllSuggestUser(int page = 1, int limit = 10)
        
        {
            var userId=_contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var currentUser=await _userManager.FindByIdAsync(userId);
            if (page <= 0) page = 1;
            if (limit <= 0) limit = 10;

            var skip = (page - 1) * limit;
            var totalCount = await _userManager.Users
                   .Where(u => u.SpecializationId == currentUser.SpecializationId)
                   .CountAsync();

            var users = await _userManager.Users.Include(u=>u.Followers).Include(u=>u.Following).Include(u=>u.Specialization).Include(u=>u.Posts)
                .Where(u => u.SpecializationId == currentUser.SpecializationId && u.Id!=userId && !u.Followers.Any(f => f.FollowerId == userId))
                .OrderBy(u => u.Followers.Count())
                .Skip(skip)
                .Take(limit)
                .Select(u => new SuggestUserDto
                {
                   Id = u.Id,
                   FollowerCount=u.Followers.Count(),
                   FollowingCount=u.Following.Count(),
                   FullName = u.FullName,
                   PostCount=u.Posts.Count(),
                   ImageUrl = u.ImageUrl,
                   Specialization = u.Specialization.Name,
                }).ToListAsync();
            return new SuggestUserPaginate
            {
                Users = users,
                TotalCount = totalCount
            };

        }

        public async Task ForgotPassword(ForgotPasswordDto model)
        {
            var user=await _userManager.FindByEmailAsync(model.Email);
            if (user == null) return;
            var token=await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken=WebUtility.UrlEncode(token);
            //var frontendUrl = _configuration["ClientSettings:FrontendUrl"];
            var resetLink = $"{_clientSettings.FrontendUrl}/reset-password?email={user.Email}&token={encodedToken}";
            var body = $@"
                   <div style='font-family: Arial, sans-serif; color: #333;'>
                       <h2 style='color: #0078D7;'>SkillLink Password Reset</h2>
                       <p>Hello,</p>
                       <p>Please click the button below to reset your password:</p>
                       <p style='text-align: center;'>
                           <a href='{resetLink}' 
                              style='display: inline-block; padding: 12px 24px; font-size: 16px; color: white; background-color: #0078D7; text-decoration: none; border-radius: 5px;'>
                              Reset Password
                           </a>
                       </p>
                       <p>If you did not request a password reset, please ignore this email.</p>
                       <hr />
                       <p style='font-size: 12px; color: gray;'>
                           This email was sent by SkillLink. 
                           If you have any questions, please contact us at <a href='mailto:support@skilllink.com'>support@skilllink.com</a>.
                       </p>
                   </div>";

            await _emailService.SendEmailAsync(user.Email, "Reset Password", body);

        }

        public async Task<bool> ResetPassword(ResetPasswordDto dto)
        {
           var user=await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return false;
            var fixedToken = dto.Token.Replace(" ", "+");
            var result = await _userManager.ResetPasswordAsync(user,fixedToken,dto.NewPassword);
            return result.Succeeded;
        }

        public async Task<IEnumerable<TopUsersDto>> GetTopFiveUsersByFollower()
        {
            var topUsers = await _ctx.Users.Include(u => u.Followers).Include(u => u.Following).Include(u => u.Posts).OrderByDescending(u => u.Followers.Count()).Take(5)
                .Select(u=>new TopUsersDto
                {
                    Id = u.Id,
                    FullName=u.FullName,
                    Image=u.ImageUrl,
                    PostCount=u.Posts.Count(),
                    FollowerCount=u.Followers.Count(),
                    FollowingCount=u.Following.Count(),
                }).ToListAsync();
            return topUsers;
        }
        public async Task<AdminUserDetailDto> GetUserForAdmin(string id)
        {
            var myId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var data = await _ctx.Users
            .Where(u => u.Id == id)
            .Select(u => new AdminUserDetailDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                PostCount = u.Posts.Count(),
                LikeCount = u.Likes.Count(),
                FollowerCount = u.Followers.Count(),
                FollowingCount = u.Following.Count(),
                Specialization = u.Specialization.Name,
                ImageUrl = u.ImageUrl,
                IsConfirmed = u.EmailConfirmed,
                SentMessagesCount = u.SentMessages.Count(),
                ReceivedMessagesCount = u.ReceivedMessages.Count(),
                NotificationCount = u.Notifications.Count(),
                CommentsCount = u.Comments.Count(),
                IsBanned = u.IsBanned,
                IsMine=id==myId?true:false,
            })
            .FirstOrDefaultAsync();
            var user =await _userManager.FindByIdAsync(id);
            var roles = await _userManager.GetRolesAsync(user);
            data.Roles = roles;


            return data;
        }
        public async Task<DashboardTotalCountDto> GetDashboardTotalCount()
        {
            var date=DateTime.UtcNow.AddDays(-7);
            var postCount=await _ctx.Posts.CountAsync();
            var notificationCount=await _ctx.Notifications.CountAsync();
            var userCount=await _ctx.Users.CountAsync();
            var newRegistrationsCount = await _ctx.Users.CountAsync(u => u.RegisterDate >= date);
            return new DashboardTotalCountDto
            {
                UserCount = userCount,
                PostCount = postCount,
                NewRegistrationsCount = newRegistrationsCount,
                NotificationCount = notificationCount,
            };
        }
        public async Task<IEnumerable<PostCountCategorydto>> GetPostCountByCategory()
        {
            var datas=await _ctx.Posts.Where(p=>p.Category!=null).GroupBy(c=>c.Category.Name).Select(p=>new PostCountCategorydto
            {
                PostCount=p.Count(),
                Category=p.Key
            }).ToListAsync();
            return datas;
        }
        public async Task<IEnumerable<RecentUserDto>> GetRecentUsers()
        {
            var date = DateTime.UtcNow.AddDays(-7);
            var users=await _ctx.Users.Where(u=>u.RegisterDate >= date).Take(6).Select(u=>new RecentUserDto
            {
                Id=u.Id,
                RegisterDate=u.RegisterDate.ToString("d"),
                FullName=u.FullName,
                ImageUrl=u.ImageUrl,
                Email=u.Email,
            }).ToListAsync();
            return users;
        }
        public async Task<IEnumerable<RecentPostDto>> GetRecentPosts()
        {
            var posts = await _ctx.Posts.Include(p => p.AppUser).OrderByDescending(p=>p.CreatedDate).Take(5).Select(p => new RecentPostDto
            {
                Id = p.Id,
                FullName = p.AppUser.FullName,
                CreatedDate = p.CreatedDate.ToString("d"),
                Title = p.Title,
            }).ToListAsync();
            return posts;
        }
        public async Task UpdateUserBanned(string targetUserId,int time)
        {
            var targetUser = await _userManager.FindByIdAsync(targetUserId);
       
            var performedById = _contextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var performedByName = _contextAccessor.HttpContext?.User?.Identity?.Name;
       
            targetUser.IsBanned = !targetUser.IsBanned;
            targetUser.EndBanTime=DateTime.Now.AddMinutes(time);
            await _userManager.UpdateAsync(targetUser);

            var action="";
            if (targetUser.IsBanned)
            {
                action = $"Banned for {time} minute";
            }
            else
            {
                action = "Unbanned";
            }

            ActionLog banned = new()
            {
                Action = action,
                UserFullName = performedByName,
                UserId = performedById,
                EntityName = targetUser.FullName,
                EntityType = "User",
                
            };
            await _ctx.ActionLogs.AddAsync(banned);
            await _ctx.SaveChangesAsync();

            await _hubContext.Clients.User(targetUserId)
                              .SendAsync("BannedOrUnBanned", new
                              {
                                  isBanned=targetUser.IsBanned,
                                  time=time,
                              });
        }

        public async Task<ManagementUserDto> ManagementUserInfo()
        {
            var myId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var existUser = await _userManager.FindByIdAsync(myId);
            if (existUser == null) throw new Exception("User notfound");
            return new ManagementUserDto
            {
                FullName = existUser.FullName,
                Email = existUser.Email,
                ImageUrl=existUser.ImageUrl,
                Roles = await _userManager.GetRolesAsync(existUser)
            };
        }

        public async Task<IEnumerable<UserPageDto>> GetAllUserForAdmin(int pageNumber,int pageSize,string? search, string sortOrder = "desc",string status = "all") 
        {
            var query = _ctx.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(u => u.FullName.ToLower().Contains(search) || u.Email.ToLower().Contains(search));
            }
            if (status.Equals("banned", StringComparison.OrdinalIgnoreCase))
                query = query.Where(u => u.IsBanned);
            else if (status.Equals("unbanned", StringComparison.OrdinalIgnoreCase))
                query = query.Where(u => !u.IsBanned);
            if (sortOrder == "asc")
            {
                query = query.OrderBy(u => u.IsBanned);
            }
            else if(sortOrder == "desc") 
            {
                query = query.OrderByDescending(u => u.RegisterDate);
            }
            var users = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserPageDto
                {
                    Id = u.Id,
                    ImageUrl = u.ImageUrl,
                    FullName = u.FullName,
                    IsBanned = u.IsBanned,
                    Email = u.Email
                })
                .ToListAsync();

            return users;
        }
        public async Task<IEnumerable<AdminLogDto>> GetAllLogs(AdminLogFilterDto filter)
        {
            int page = filter.Page <= 0 ? 1 : filter.Page;
            int pageSize = filter.PageSize <= 0 ? 15 : filter.PageSize;
            var query = _ctx.ActionLogs.AsQueryable();
            if (!string.IsNullOrWhiteSpace(filter.EntityType))
                query = query.Where(x => x.EntityType == filter.EntityType);
            if (!string.IsNullOrWhiteSpace(filter.Action))
            {
                if (filter.Action != "Unbanned")
                {
                    var action = filter.Action.ToLower().Trim() + " for";
                    query = query.Where(x => x.Action.ToLower().Contains(action));
                }
                else
                {
                    query = query.Where(x => x.Action.ToLower()==filter.Action);

                }

            }
            if (!string.IsNullOrWhiteSpace(filter.UserFullName))
                query = query.Where(x => x.UserFullName.ToLower().Contains(filter.UserFullName.ToLower()));

            if (!string.IsNullOrWhiteSpace(filter.SelectedDate))
            {
                if (int.TryParse(filter.SelectedDate, out var selectedDay))  
                {
                    var currentDate = DateTime.Today; 

                    query = query.Where(l => l.CreatedDate.Day == selectedDay && l.CreatedDate.Month == currentDate.Month && l.CreatedDate.Year == currentDate.Year);
                }
            }
            else
            {
                query = query.Where(l => l.CreatedDate.Date == DateTime.Today);
            }
            var pageQuery = query
                .OrderByDescending(x => x.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
            return await pageQuery.Select(x => new AdminLogDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserFullName = x.UserFullName,
                Action = x.Action,
                EntityType = x.EntityType,
                EntityName = x.EntityName,
                ActionDate = x.CreatedDate
            }).ToListAsync();
        }




        public async Task ContactMail(string name, string email, string message)
        {
            var subject = $"New Contact Message from {name}";
            var body = $@"
            <h2>Contact Form Submission</h2>
            <p><strong>Name:</strong> {name}</p>
            <p><strong>Email:</strong> {email}</p>
            <p><strong>Message:</strong><br/>{message}</p>
        ";

            await _emailService.SendEmailAsync(_adminEmail, subject, body);
        }
    }


}


