namespace AnalisisVentas.Core.Application.ViewModels
{
    public class OrdersViewModel
    {
        public int OrderID { get; set; }
        public required int CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";

        // Relación con Customer
        public CustomersViewModel Customer { get; set; } = null!;
        public DataSourceViewModel? DataSource { get; set; } = null!;

    }
}
