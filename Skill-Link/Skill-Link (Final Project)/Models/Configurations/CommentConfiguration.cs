using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Skill_Link__Final_Project_.Models.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment>
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder.Property(c=>c.Message).IsRequired();
            builder.Property(c => c.Message).HasMaxLength(255);
            builder.Property(c => c.PostId).IsRequired();
            builder.Property(c => c.AppUserId).IsRequired();
        }
    }
}
