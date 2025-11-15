
using Microsoft.EntityFrameworkCore;

namespace Skill_Link__Final_Project_.Service
{
    public class BackgroundJobService : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        public BackgroundJobService(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await CleanDeletedMediaFilesAsync(stoppingToken);
                await UnbanExpiredUsersAsync(stoppingToken);
                await CleanDeletedMediaFilesAsync(stoppingToken);
            }
        }
        private async Task CleanOldLogsAsync(CancellationToken ct)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var lastMonth = DateTime.Now.AddMonths(-1);
            var oldLogs = await ctx.ActionLogs
                 .Where(log => log.CreatedDate<lastMonth )
                 .ToListAsync(ct);

            ctx.RemoveRange(oldLogs);
            await ctx.SaveChangesAsync(ct);

        }
        private async Task UnbanExpiredUsersAsync(CancellationToken ct)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var now = DateTime.Now;

            var expiredUsers = await ctx.Users
                .Where(u => u.IsBanned && u.EndBanTime != null && u.EndBanTime <= now)
                .ToListAsync(ct);

            foreach (var user in expiredUsers)
            {
                user.IsBanned = false;
                user.EndBanTime = null;
            }

            if (expiredUsers.Count > 0)
            {
                await ctx.SaveChangesAsync(ct);
            }
        }
        private async Task CleanDeletedMediaFilesAsync(CancellationToken ct)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var s3Service = scope.ServiceProvider.GetRequiredService<S3Service>();

            var filesToDelete = await ctx.DeletedMedias
                .Where(f => f.CreatedDate <= DateTime.Now.AddSeconds(-10))
                .ToListAsync(ct);

            foreach (var file in filesToDelete)
            {
                if (file.MediaUrl is not null)
                {
                    await s3Service.DeleteFileByUrlAsync(file.MediaUrl);
                }
                ctx.DeletedMedias.Remove(file);
            }

            await ctx.SaveChangesAsync(ct);
        }

    }
}
