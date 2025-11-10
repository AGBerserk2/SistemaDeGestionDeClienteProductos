namespace AnalisisVentas.Core.Application.Dto
{
    public class CategoryDto
    {
        public int CategoryID { get; set; }
        public required string Name { get; set; }
        public List<ProductDto>? Products { get; set; }
    }
}