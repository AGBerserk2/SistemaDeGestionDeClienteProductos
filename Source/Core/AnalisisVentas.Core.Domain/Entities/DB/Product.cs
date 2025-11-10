
namespace AnalisisVentas.Core.Domain.Entities.DB
{
    public class Product
    {
         public int ProductID { get; set; }
        public required string ProductName { get; set; } 
        public required int CategoryID { get; set; }
        public required decimal Price { get; set; }
        public required int Stock { get; set; }

        public Category? Category { get; set; }
        public ICollection<Orders>? Orders { get; set; }
        public DataSource? DataSource { get; set; }

        public ICollection<order_details>? OrderDetails { get; set; }
    }
}
