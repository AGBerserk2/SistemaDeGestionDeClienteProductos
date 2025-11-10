
namespace AnalisisVentas.Core.Domain.Entities.CSV
{
    public class Orders
    {
        public int OrderID { get; set; }
        public required int CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
