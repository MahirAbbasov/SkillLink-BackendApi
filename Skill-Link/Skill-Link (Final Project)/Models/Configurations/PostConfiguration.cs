using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Skill_Link__Final_Project_.Models.Configurations
{
    public class PostConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.Property(p => p.IsVideo).IsRequired();
            builder.Property(p=>p.MediaUrl).IsRequired();
            builder.Property(p=>p.Title).IsRequired();
            builder.Property(p => p.Title).HasMaxLength(100);
            builder.Property(p => p.Description).IsRequired();
            builder.Property(p => p.Description).HasColumnType("nvarchar(max)");
            builder.Property(p => p.MediaUrl).IsRequired();
            builder.Property(p=>p.CategoryId).IsRequired();
            builder.Property(p => p.AppUserId).IsRequired();
        }
    }
}
