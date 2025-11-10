using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DataWareHouse
{
     public class DimDataSourceEntityConfiguration : IEntityTypeConfiguration<DimDataSource>
    {
        public void Configure(EntityTypeBuilder<DimDataSource> builder)
        {
            builder.ToTable("DimDataSource");

            builder.HasKey(s => s.DataSourceKey);

            builder.Property(s => s.FileName)
                .HasMaxLength(200);

            builder.Property(s => s.FileType)
                .HasMaxLength(50);

            builder.Property(s => s.Description)
                .HasMaxLength(255);
        }
    }
}
