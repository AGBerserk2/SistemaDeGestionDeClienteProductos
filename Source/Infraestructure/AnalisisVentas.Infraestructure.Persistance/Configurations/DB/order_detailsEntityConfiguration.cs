using AnalisisVentas.Core.Domain.Entities.DB;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnalisisVentas.Infraestructure.Persistance.Configurations.DB
{
    public class order_detailsEntityConfiguration : IEntityTypeConfiguration<order_details>
    {
        public void Configure(EntityTypeBuilder<order_details> builder)
        {
            // Nombre de la tabla
            builder.ToTable("OrderDetails"); // Renombra la tabla a una convención más estándar

            // Clave Primaria
            builder.HasKey(od => od.OrderDetailID);

            // Propiedades
            builder.Property(od => od.Quantity).IsRequired();
            builder.Property(od => od.TotalPrice).IsRequired().HasColumnType("decimal(18, 2)"); // Tipo de datos para precisión decimal

            // Relaciones

            // Un Detalle pertenece a una Orden
            builder.HasOne(od => od.Order)
                .WithMany() // La clase Orders no tiene una colección de OrderDetails, se asume 1:N unidireccional o la entidad Product lo maneja. Si quieres bidireccional, agrega ICollection<order_details>? OrderDetails a Orders.
                .HasForeignKey(od => od.OrderID)
                .IsRequired();

            // Un Detalle pertenece a un Producto
            builder.HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductID)
                .IsRequired();

            // Un Detalle tiene un Origen de Datos (DataSource)
            builder.HasOne(od => od.DataSource)
                .WithMany(ds => ds.OrderDetails)
                .HasForeignKey("SourceID") // Asume que necesitas una FK a DataSource, si no está en la entidad order_details, EF Core la creará. Si ya está en la entidad order_details, usa esa propiedad (ej: od.SourceID)
                .IsRequired(false);
        }
    }
}