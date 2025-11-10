namespace AnalisisVentas.Core.Domain.Entities.DB
{
    public class order_details
    {
       public int OrderDetailID { get; set; } 
        public required int OrderID { get; set; }
        public required int ProductID { get; set; }
        public required int Quantity { get; set; }
        public required decimal TotalPrice { get; set; }
        public Orders? Order { get; set; }
        public Product? Product { get; set; }
        public DataSource? DataSource { get; set; } 
    }
}
