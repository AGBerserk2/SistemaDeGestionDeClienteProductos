namespace AnalisisVentas.Core.Domain.Entities.DB
{
    public class DataSource
    {
        public int SourceID { get; set; }
        public required string FileName { get; set; } 
        public required string FileType { get; set; } 
        public required string FilePath { get; set; } 
        public string? Description { get; set; }
        public ICollection<Customers>? Customers { get; set; }
        public ICollection<Product>? Products { get; set; }
        public ICollection<Orders>? Orders { get; set; }
        public ICollection<order_details>? OrderDetails { get; set; }
    }
}
