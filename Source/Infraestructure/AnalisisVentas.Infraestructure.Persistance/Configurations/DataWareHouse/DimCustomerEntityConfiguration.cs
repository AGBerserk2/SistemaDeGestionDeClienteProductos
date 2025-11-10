using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DataWareHouse
{
    public class DimCustomerEntityConfiguration : IEntityTypeConfiguration<DimCustomer>
    {
        public void Configure(EntityTypeBuilder<DimCustomer> builder)
        {
            builder.ToTable("DimCustomer");

            builder.HasKey(c => c.CustomerKey);

            builder.Property(c => c.FullName)
                .HasMaxLength(150);

            builder.Property(c => c.Email)
                .HasMaxLength(150);

            builder.Property(c => c.Phone)
                .HasMaxLength(50);

            builder.Property(c => c.City)
                .HasMaxLength(100);

            builder.Property(c => c.Country)
                .HasMaxLength(100);
        }
    }
}
