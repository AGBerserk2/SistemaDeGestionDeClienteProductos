
namespace AnalisisVentas.Core.Domain.Entities.CSV
{
    public class Product
    {
         public int ProductID { get; set; }
        public required string ProductName { get; set; } 
        public required int CategoryID { get; set; }
        public required decimal Price { get; set; }
        public required int Stock { get; set; }
    }
}
