using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Skill_Link__Final_Project_.Models.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.Property(n=>n.Message).IsRequired();
            builder.Property(n=>n.Message).HasMaxLength(100);
            builder.Property(n => n.Type).IsRequired();
            builder.Property(n => n.AppUserId).IsRequired();
            builder.Property(n => n.SenderId).IsRequired();
        }
    }
}
