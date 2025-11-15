using Amazon.S3;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Skill_Link__Final_Project_.Helper;
using Skill_Link__Final_Project_.Hub;
using Skill_Link__Final_Project_.Models;
using Skill_Link__Final_Project_.Service;
using Skill_Link__Final_Project_Hubs;
using Skill_Link__Final_Project_Middlewares;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Xabe.FFmpeg;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FinalProject",
        policy =>
        {
            policy.WithOrigins("https://app-skilllink.netlify.app", "https://skilllinkadmin1.netlify.app", "http://localhost:5173", "http://localhost:5174")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

FFmpeg.SetExecutablesPath(Path.Combine(Directory.GetCurrentDirectory(), "Helper", "bin"));

var conString = builder.Configuration.GetConnectionString("DefaultDatabase") ??
    throw new InvalidOperationException("Connection string 'DefaultDatabase' not found.");
builder.Services.AddDbContext<AppDbContext>(options =>
   options.UseSqlServer(conString));

builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR();

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
});


builder.Host.UseSerilog();

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    options.User.AllowedUserNameCharacters =
    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = true;
});
builder.Services.Configure<ClientSettings>(builder.Configuration.GetSection("ClientSettings"));
builder.Services.Configure<JWTSetting>(builder.Configuration.GetSection("JWTSettings"));

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

try
{
    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .CreateLogger();
}
catch (Exception ex)
{
    Console.WriteLine("Serilog konfiqurasiya xetasi: " + ex);
    throw;
}
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(cfg =>
    {
        cfg.RequireHttpsMetadata = false;
        cfg.SaveToken = true;
        cfg.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Issuer"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"])),
            ClockSkew = TimeSpan.Zero,

            RoleClaimType = ClaimTypes.Role
        };

        cfg.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    (path.StartsWithSegments("/notificationhub") || path.StartsWithSegments("/chathub") || path.StartsWithSegments("/commenthub") || path.StartsWithSegments("/posthub")))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddHostedService<BackgroundJobService>();
builder.Services.AddSingleton<IUserIdProvider, NameIdentitfierUserIdProvider>();
builder.Services.AddSingleton<IAmazonS3>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var accessKey = config["AWS:AccessKey"];
    var secretKey = config["AWS:SecretKey"];
    var region = config["AWS:Region"];

    var awsCredentials = new Amazon.Runtime.BasicAWSCredentials(accessKey, secretKey);
    var awsConfig = new AmazonS3Config
    {
        RegionEndpoint = Amazon.RegionEndpoint.GetBySystemName(region)
    };
    return new AmazonS3Client(awsCredentials, awsConfig);
});

builder.Services.AddFluentValidationAutoValidation();

var assemblies = AppDomain.CurrentDomain.GetAssemblies();

foreach (var assembly in assemblies)
{
    builder.Services.AddValidatorsFromAssembly(assembly);
}

builder.Services.AddScoped<S3Service>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddServiceLayer();
builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.WebHost.ConfigureKestrel(options =>
{
    builder.Configuration.GetSection("Kestrel:Limits").Bind(options.Limits);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("FinalProject");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseExceptionHandler();

app.MapControllers();
app.MapHub<NotificationHub>("/notificationhub");
app.MapHub<ChatHub>("/chathub");
app.MapHub<CommentHub>("/commenthub");
app.MapHub<PostHub>("/posthub");


app.Run();
