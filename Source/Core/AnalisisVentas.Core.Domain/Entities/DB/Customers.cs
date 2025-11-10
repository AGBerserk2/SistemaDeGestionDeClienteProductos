namespace AnalisisVentas.Core.Domain.Entities.DB
{
    public class Customers
    {
        public int CustomerID { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public required string City { get; set; }
        public required string Country { get; set; }
        public int? SourceID { get; set; }
        public DataSource? DataSource { get; set; }

        public ICollection<Orders>? Orders { get; set; }
    }
}
