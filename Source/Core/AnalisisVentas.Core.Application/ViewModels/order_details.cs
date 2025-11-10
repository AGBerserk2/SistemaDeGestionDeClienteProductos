namespace AnalisisVentas.Core.Application.ViewModels
{
    public class order_detailsViewModel
    {
       public int OrderDetailID { get; set; } 
        public required int OrderID { get; set; }
        public required int ProductID { get; set; }
        public required int Quantity { get; set; }
        public required decimal TotalPrice { get; set; }
        public OrdersViewModel? Order { get; set; }
        public ProductViewModel? Product { get; set; }
        public DataSourceViewModel? DataSource { get; set; } 
    }
}
