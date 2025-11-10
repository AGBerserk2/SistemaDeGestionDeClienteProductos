using AnalisisVentas.Core.Domain.Entities.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DB
{
    public class CategoryEntityConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            // Clave Primaria
            builder.HasKey(c => c.CategoryID);

            // Propiedades
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100); // Ejemplo de longitud máxima

            // Relaciones: Una Categoría tiene muchos Productos
            builder.HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryID)
                .IsRequired();
        }
    }
}