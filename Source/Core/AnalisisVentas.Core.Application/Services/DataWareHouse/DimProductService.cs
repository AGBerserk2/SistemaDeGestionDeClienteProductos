using AnalisisVentas.Core.Application.Dto.DataWareHouse;
using AnalisisVentas.Core.Application.Interfaces.DataWareHouse;
using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using AnalisisVentas.Core.Domain.Interfaces;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Services.DataWareHouse
{
    public class DimProductsService : GenericService<DimProduct, DimProductDto>, IDimProductsService
    {
        public DimProductsService(IGenericRepository<DimProduct> repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}