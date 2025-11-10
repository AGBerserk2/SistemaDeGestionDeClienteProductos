using AnalisisVentas.Core.Application.Dto;

namespace AnalisisVentas.Core.Application.Interfaces.CSV
{
    public interface ICsvService
    {
        List<ProductDto> ReadProductsFromCsv(string filePath);
        List<CustomersDto> ReadCustomersFromCsv(string filePath);
        List<CategoryDto> ReadCategoriesFromCsv(string filePath);
        List<order_detailsDto> ReadOrderDetailsFromCsv(string filePath);
        List<OrdersDto> ReadOrdersFromCsv(string filePath);
    }
}