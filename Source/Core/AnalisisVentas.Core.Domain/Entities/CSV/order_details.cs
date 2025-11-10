namespace AnalisisVentas.Core.Domain.Entities.CSV
{
    public class order_details
    {
       public int OrderDetailID { get; set; } 
        public required int OrderID { get; set; }
        public required int ProductID { get; set; }
        public required int Quantity { get; set; }
        public required decimal TotalPrice { get; set; }
    }
}
