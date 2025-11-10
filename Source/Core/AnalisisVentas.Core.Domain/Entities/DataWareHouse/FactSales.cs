namespace AnalisisVentas.Core.Domain.Entities.DataWareHouse
{
    public class FactSales
    {
        public int FactSalesID { get; set; }
        public int DateKey { get; set; }
        public int ProductKey { get; set; }
        public int CustomerKey { get; set; }
        public int CategoryKey { get; set; }
        public int? DataSourceKey { get; set; }

        // Medidas (Métricas)
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }

        // Datos auxiliares
        public string? OrderStatus { get; set; }
    }
}