using AnalisisVentas.Core.Domain.Entities.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DB
{
    public class DataSourceEntityConfiguration: IEntityTypeConfiguration<DataSource>
    {
    public void Configure(EntityTypeBuilder<DataSource> builder)
        {
            // Clave Primaria
            builder.HasKey(ds => ds.SourceID);

            // Propiedades
            builder.Property(ds => ds.FileName).IsRequired().HasMaxLength(255);
            builder.Property(ds => ds.FileType).IsRequired().HasMaxLength(50);
            builder.Property(ds => ds.FilePath).IsRequired().HasMaxLength(500);
            builder.Property(ds => ds.Description).HasMaxLength(1000); // Es nullable
            
            }
    }
}
