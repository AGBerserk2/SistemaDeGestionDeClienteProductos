using AnalisisVentas.Core.Domain.Entities.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DB
{
    public class CustomersEntityConfiguration : IEntityTypeConfiguration<Customers>
    {
        public void Configure(EntityTypeBuilder<Customers> builder)
        {
            // Nombre de la tabla
            builder.ToTable("Customers"); // Aunque es plural, mejor ser explícito

            // Clave Primaria
            builder.HasKey(c => c.CustomerID);

            // Propiedades
            builder.Property(c => c.FirstName).IsRequired().HasMaxLength(50);
            builder.Property(c => c.LastName).IsRequired().HasMaxLength(50);
            builder.Property(c => c.Email).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Phone).IsRequired().HasMaxLength(20);
            builder.Property(c => c.City).IsRequired().HasMaxLength(50);
            builder.Property(c => c.Country).IsRequired().HasMaxLength(50);

            // Relaciones

            // Un Cliente tiene un Origen de Datos (DataSource)
            builder.HasOne(c => c.DataSource)
                .WithMany(ds => ds.Customers)
                .HasForeignKey(c => c.SourceID)
                .IsRequired(false); // SourceID es nullable (int?)

            // Un Cliente tiene muchas Órdenes
            builder.HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerID)
                .IsRequired();
        }
    }
}
