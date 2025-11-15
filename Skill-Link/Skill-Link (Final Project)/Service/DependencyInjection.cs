using Skill_Link__Final_Project_.Service.Interfaces;

namespace Skill_Link__Final_Project_.Service
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServiceLayer(this IServiceCollection services)
        {

            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ISubCategoryService, SubCategoryService>();
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<ILikeService, LikeService>();
            services.AddScoped<ISpecializationService, SpecializationService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IUserFollowService, UserFollowService>();
            services.AddScoped<IPrivateChatService, PrivateChatService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IUserReportService, UserReportService>();






            return services;
        }
    }
}
