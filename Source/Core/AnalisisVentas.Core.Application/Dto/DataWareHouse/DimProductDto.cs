namespace AnalisisVentas.Core.Application.Dto.DataWareHouse
{
    public class DimProductDto
    {
         public int ProductKey { get; set; }
        public int? ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? CategoryName { get; set; }
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
        public int? SourceID { get; set; }
    }
}