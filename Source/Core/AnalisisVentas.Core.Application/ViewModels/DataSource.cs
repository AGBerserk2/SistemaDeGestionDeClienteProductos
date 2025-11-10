namespace AnalisisVentas.Core.Application.ViewModels
{
    public class DataSourceViewModel
    {
        public int SourceID { get; set; }
        public required string FileName { get; set; } 
        public required string FileType { get; set; } 
        public required string FilePath { get; set; } 
        public string? Description { get; set; }
        public ICollection<CustomersViewModel>? Customers { get; set; }
        public ICollection<ProductViewModel>? Products { get; set; }
        public ICollection<OrdersViewModel>? Orders { get; set; }
        public ICollection<order_detailsViewModel>? OrderDetails { get; set; }
    }
}
