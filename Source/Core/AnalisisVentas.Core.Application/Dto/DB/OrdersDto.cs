
namespace AnalisisVentas.Core.Application.Dto
{
    public class OrdersDto
    {
        public int OrderID { get; set; }
        public required int CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";

        // Relación con Customer
        public CustomersDto Customer { get; set; } = null!;
        public DataSourceDto? DataSource { get; set; } = null!;

    }
}
