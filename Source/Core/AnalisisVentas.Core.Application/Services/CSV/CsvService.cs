using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Application.Interfaces.CSV;
using AnalisisVentas.Infraestructure.Persistance.Repositories.CSV;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Services.CSV
{
    public class CsvService : ICsvService
    {
        private readonly IMapper _mapper;
        private CsvRepository _csvRepository;
        public CsvService(IMapper mapper)
        {
            _mapper = mapper;
            _csvRepository = new CsvRepository();
        }
        public List<CategoryDto> ReadCategoriesFromCsv(string filePath)
        {
            return _mapper.Map<List<CategoryDto>>(_csvRepository.GetCategories(filePath));
        }

        public List<CustomersDto> ReadCustomersFromCsv(string filePath)
        {
            return _mapper.Map<List<CustomersDto>>(_csvRepository.GetCustomers(filePath));
        }

        public List<order_detailsDto> ReadOrderDetailsFromCsv(string filePath)
        {
            return _mapper.Map<List<order_detailsDto>>(_csvRepository.GetOrderDetails(filePath));
        }

        public List<OrdersDto> ReadOrdersFromCsv(string filePath)
        {
            return _mapper.Map<List<OrdersDto>>(_csvRepository.GetOrders(filePath));
        }

        public List<ProductDto> ReadProductsFromCsv(string filePath)
        {
            return _mapper.Map<List<ProductDto>>(_csvRepository.GetProducts(filePath));
        }
    }
}