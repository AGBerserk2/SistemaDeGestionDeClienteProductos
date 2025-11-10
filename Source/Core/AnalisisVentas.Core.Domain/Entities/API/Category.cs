namespace AnalisisVentas.Core.Domain.Entities.API
{
    public class Category
    {
        public int CategoryID { get; set; }
        public required string Name { get; set; }
        public List<Product>? Products { get; set; }
    }
}