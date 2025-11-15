using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Skill_Link__Final_Project_.Models.Configurations
{
    public class PrivateChatConfiguration : IEntityTypeConfiguration<PrivateChat>
    {
        public void Configure(EntityTypeBuilder<PrivateChat> builder)
        {
            builder.Property(pc=>pc.Message).IsRequired();
            builder.Property(pc => pc.Message).HasColumnType("nvarchar(max)");
            builder.Property(pc => pc.SenderId).IsRequired();
            builder.Property(pc => pc.ReceiverId).IsRequired();
        }
    }
}
