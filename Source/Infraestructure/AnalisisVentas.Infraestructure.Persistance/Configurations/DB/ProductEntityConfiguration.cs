using AnalisisVentas.Core.Domain.Entities.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DB
{
    public class ProductEntityConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Clave Primaria
            builder.HasKey(p => p.ProductID);

            // Propiedades
            builder.Property(p => p.ProductName).IsRequired().HasMaxLength(255);
            builder.Property(p => p.Price).IsRequired().HasColumnType("decimal(18, 2)");
            builder.Property(p => p.Stock).IsRequired();

            // Relaciones

            // Un Producto pertenece a una Categoría
            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryID)
                .IsRequired();

            // Un Producto tiene un Origen de Datos (DataSource)
            builder.HasOne(p => p.DataSource)
                .WithMany(ds => ds.Products)
                .HasForeignKey("SourceID") // Asume una FK a DataSource. Si no está en la entidad Product, EF Core la creará.
                .IsRequired(false); // DataSource es nullable en la entidad Product

            // Un Producto tiene muchos OrderDetails
            builder.HasMany(p => p.OrderDetails)
                .WithOne(od => od.Product)
                .HasForeignKey(od => od.ProductID)
                .IsRequired();

        }
    }
}
