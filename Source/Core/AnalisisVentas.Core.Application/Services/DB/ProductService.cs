using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Application.Interfaces.DB;
using AnalisisVentas.Core.Domain.Entities.DB;
using AnalisisVentas.Core.Domain.Interfaces.DB;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Services.DB
{
    public class ProductService : GenericService<Product, ProductDto>, IProductService
    {
        public ProductService(IProductRepository context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}