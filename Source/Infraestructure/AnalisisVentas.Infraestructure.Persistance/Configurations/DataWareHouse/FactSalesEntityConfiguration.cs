using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DataWareHouse
{
   public class FactSalesEntityConfiguration : IEntityTypeConfiguration<FactSales>
    {
        public void Configure(EntityTypeBuilder<FactSales> builder)
        {
            builder.ToTable("FactSales");

            builder.HasKey(f => f.FactSalesID);

            // Relaciones con dimensiones (si deseas mantener integridad referencial)
            builder.HasOne<DimCustomer>()
                .WithMany()
                .HasForeignKey(f => f.CustomerKey)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<DimProduct>()
                .WithMany()
                .HasForeignKey(f => f.ProductKey)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<DimCategory>()
                .WithMany()
                .HasForeignKey(f => f.CategoryKey)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<DimDate>()
                .WithMany()
                .HasForeignKey(f => f.DateKey)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<DimDataSource>()
                .WithMany()
                .HasForeignKey(f => f.DataSourceKey)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(f => f.TotalPrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(f => f.OrderStatus)
                .HasMaxLength(50);
        }
    }
}
