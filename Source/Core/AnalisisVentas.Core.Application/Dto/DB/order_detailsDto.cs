namespace AnalisisVentas.Core.Application.Dto
{
    public class order_detailsDto
    {
       public int OrderDetailID { get; set; } 
        public required int OrderID { get; set; }
        public required int ProductID { get; set; }
        public required int Quantity { get; set; }
        public required decimal TotalPrice { get; set; }
        public OrdersDto? Order { get; set; }
        public ProductDto? Product { get; set; }
        public DataSourceDto? DataSource { get; set; } 
    }
}
