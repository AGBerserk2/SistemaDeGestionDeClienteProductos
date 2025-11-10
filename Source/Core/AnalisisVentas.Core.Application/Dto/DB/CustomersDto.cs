namespace AnalisisVentas.Core.Application.Dto
{
    public class CustomersDto
    {
        public int CustomerID { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public required string City { get; set; }
        public required string Country { get; set; }
        public int? SourceID { get; set; }
        public DataSourceDto? DataSource { get; set; }

        public List<OrdersDto>? Orders { get; set; }
    }
}
