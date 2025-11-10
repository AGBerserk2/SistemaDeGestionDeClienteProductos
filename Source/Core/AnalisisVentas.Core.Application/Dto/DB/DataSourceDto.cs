namespace AnalisisVentas.Core.Application.Dto
{
    public class DataSourceDto
    {
        public int SourceID { get; set; }
        public required string FileName { get; set; } 
        public required string FileType { get; set; } 
        public required string FilePath { get; set; } 
        public string? Description { get; set; }
        public List<CustomersDto>? Customers { get; set; }
        public List<ProductDto>? Products { get; set; }
        public List<OrdersDto>? Orders { get; set; }
        public List<order_detailsDto>? OrderDetails { get; set; }
    }
}
