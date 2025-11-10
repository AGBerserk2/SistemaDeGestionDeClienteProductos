
namespace AnalisisVentas.Core.Domain.Entities.DB
{
    public class Orders
    {
        public int OrderID { get; set; }
        public required int CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";

        // Relación con Customer
        public Customers Customer { get; set; } = null!;
        public DataSource? DataSource { get; set; } = null!;

    }
}
