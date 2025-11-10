using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DataWareHouse
{
      public class DimDateEntityConfiguration : IEntityTypeConfiguration<DimDate>
    {
        public void Configure(EntityTypeBuilder<DimDate> builder)
        {
            builder.ToTable("DimDate");

            builder.HasKey(d => d.DateKey);

            builder.Property(d => d.Date)
                .HasColumnType("date");

            builder.Property(d => d.MonthName)
                .HasMaxLength(20);

            builder.Property(d => d.DayOfWeek)
                .HasMaxLength(20);
        }
    }
}
