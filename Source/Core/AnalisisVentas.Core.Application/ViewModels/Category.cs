namespace AnalisisVentas.Core.Application.ViewModels
{
    public class CategoryViewModel
    {
        public int CategoryID { get; set; }
        public required string Name { get; set; }
        public List<ProductViewModel>? Products { get; set; }
    }
}