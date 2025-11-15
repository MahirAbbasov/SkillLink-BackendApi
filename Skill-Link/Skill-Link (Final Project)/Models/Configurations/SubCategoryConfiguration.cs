using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Skill_Link__Final_Project_.Models.Configurations
{
    public class SubCategoryConfiguration : IEntityTypeConfiguration<SubCategory>
    {
        public void Configure(EntityTypeBuilder<SubCategory> builder)
        {
            builder.Property(sc=>sc.Name).IsRequired();
            builder.Property(sc=>sc.Name).HasMaxLength(60);
            builder.Property(sc => sc.CategoryId).IsRequired();

        }
    }
}
