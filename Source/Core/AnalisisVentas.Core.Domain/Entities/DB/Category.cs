namespace AnalisisVentas.Core.Domain.Entities.DB
{
    public class Category
    {
        public int CategoryID { get; set; }
        public required string Name { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}