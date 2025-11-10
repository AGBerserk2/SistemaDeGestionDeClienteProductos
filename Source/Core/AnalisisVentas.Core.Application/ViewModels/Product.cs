namespace AnalisisVentas.Core.Application.ViewModels
{
    public class ProductViewModel
    {
         public int ProductID { get; set; }
        public required string ProductName { get; set; } 
        public required int CategoryID { get; set; }
        public required decimal Price { get; set; }
        public required int Stock { get; set; }

        public CategoryViewModel? Category { get; set; }
        public List<OrdersViewModel>? Orders { get; set; }
        public DataSourceViewModel? DataSource { get; set; }

        public List<order_detailsViewModel>? OrderDetails { get; set; }
    }
}
