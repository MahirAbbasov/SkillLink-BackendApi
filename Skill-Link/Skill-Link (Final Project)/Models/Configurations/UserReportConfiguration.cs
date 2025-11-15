using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Skill_Link__Final_Project_.Models.Configurations
{
    public class UserReportConfiguration : IEntityTypeConfiguration<UserReport>
    {
        public void Configure(EntityTypeBuilder<UserReport> builder)
        {
            builder.Property(c => c.ReportedUserId).IsRequired().HasMaxLength(450);
            builder.Property(c => c.ReporterId).IsRequired().HasMaxLength(450);
            builder.Property(c => c.TargetType).IsRequired().HasMaxLength(15);
            builder.Property(c => c.Note).HasMaxLength(50);
        }
    }
}
