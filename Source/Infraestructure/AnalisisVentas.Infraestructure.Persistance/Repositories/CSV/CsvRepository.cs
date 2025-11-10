using System.Globalization;
using AnalisisVentas.Core.Domain.Entities.CSV;
using AnalisisVentas.Core.Domain.Interfaces.CSV;
using CsvHelper;
using CsvHelper.Configuration;

namespace AnalisisVentas.Infraestructure.Persistance.Repositories.CSV
{
    public class CsvRepository : ICsvRepository
    {
        public List<Customers> GetCustomers(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null
            });

            return csv.GetRecords<Customers>().ToList();
        }
        public List<Category> GetCategories(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null
            });
            return csv.GetRecords<Category>().ToList();
        }

        public List<Product> GetProducts(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null
            });

            return csv.GetRecords<Product>().ToList();
        }

        public List<Orders> GetOrders(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null
            });

            return csv.GetRecords<Orders>().ToList();
        }

        public List<order_details> GetOrderDetails(string filePath)
        {
            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = ",",
                HeaderValidated = null,
                MissingFieldFound = null
            });

            return csv.GetRecords<order_details>().ToList();
        }
    }
}
