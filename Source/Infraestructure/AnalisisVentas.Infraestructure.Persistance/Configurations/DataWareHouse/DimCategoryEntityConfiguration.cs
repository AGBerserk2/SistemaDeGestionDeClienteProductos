using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DataWareHouse
{
   public class DimCategoryEntityConfiguration : IEntityTypeConfiguration<DimCategory>
    {
        public void Configure(EntityTypeBuilder<DimCategory> builder)
        {
            builder.ToTable("DimCategory");

            builder.HasKey(c => c.CategoryKey);

            builder.Property(c => c.CategoryName)
                .HasMaxLength(100);
        }
    }
}