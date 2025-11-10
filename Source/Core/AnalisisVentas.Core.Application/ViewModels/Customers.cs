namespace AnalisisVentas.Core.Application.ViewModels
{
    public class CustomersViewModel
    {
        public int CustomerID { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public required string City { get; set; }
        public required string Country { get; set; }
        public int? SourceID { get; set; }
        public DataSourceViewModel? DataSource { get; set; }

        public List<OrdersViewModel>? Orders { get; set; }
    }
}
