
namespace AnalisisVentas.Core.Application.Dto
{
    public class ProductDto
    {
         public int ProductID { get; set; }
        public required string ProductName { get; set; } 
        public required int CategoryID { get; set; }
        public required decimal Price { get; set; }
        public required int Stock { get; set; }

        public CategoryDto? Category { get; set; }
        public List<OrdersDto>? Orders { get; set; }
        public DataSourceDto? DataSource { get; set; }

        public List<order_detailsDto>? OrderDetails { get; set; }
    }
}
