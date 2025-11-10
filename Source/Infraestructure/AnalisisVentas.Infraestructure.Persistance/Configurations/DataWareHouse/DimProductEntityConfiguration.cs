using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DataWareHouse
{
 public class DimProductEntityConfiguration : IEntityTypeConfiguration<DimProduct>
    {
        public void Configure(EntityTypeBuilder<DimProduct> builder)
        {
            builder.ToTable("DimProduct");

            builder.HasKey(p => p.ProductKey);

            builder.Property(p => p.ProductName)
                .HasMaxLength(200);

            builder.Property(p => p.CategoryName)
                .HasMaxLength(100);

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
        }
    }
}