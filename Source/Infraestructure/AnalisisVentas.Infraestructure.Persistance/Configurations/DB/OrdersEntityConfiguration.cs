using AnalisisVentas.Core.Domain.Entities.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DB
{
    public class OrdersEntityConfiguration: IEntityTypeConfiguration<Orders>
    {
   public void Configure(EntityTypeBuilder<Orders> builder)
        {
            // Clave Primaria
            builder.HasKey(o => o.OrderID);

            // Propiedades
            builder.Property(o => o.OrderDate).IsRequired();
            builder.Property(o => o.Status).IsRequired().HasMaxLength(50).HasDefaultValue("Pending");

            // Relaciones
            
            // Una Orden pertenece a un Cliente
            builder.HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerID)
                .IsRequired();
            
            // Una Orden tiene un Origen de Datos (DataSource)
            builder.HasOne(o => o.DataSource)
                .WithMany(ds => ds.Orders)
                .HasForeignKey("SourceID") // Asume que necesitas una FK a DataSource, si no está en la entidad Orders, EF Core la creará. Si ya está en la entidad Orders, usa esa propiedad (ej: o.SourceID)
                .IsRequired(false); // DataSource es nullable en la entidad Orders

            // Una Orden tiene muchos OrderDetails (Relación Many-to-Many a través de order_details)
            // Se configura en OrderDetailConfiguration.
        }

    }
}
