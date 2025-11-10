using AnalisisVentas.Core.Domain.Entities.CSV;

namespace AnalisisVentas.Core.Domain.Interfaces.CSV
{
    public interface ICsvRepository
    {
        List<Category> GetCategories(string filePath);
        List<Customers> GetCustomers(string filePath);
        List<order_details> GetOrderDetails(string filePath);
        List<Orders> GetOrders(string filePath);
        List<Product> GetProducts(string filePath);
    }
}