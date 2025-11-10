using AnalisisVentas.Core.Application.Dto.DataWareHouse;
using AnalisisVentas.Core.Application.Interfaces.DataWareHouse;
using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using AnalisisVentas.Core.Domain.Interfaces;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Services.DataWareHouse
{
    public class DimCategoryService : GenericService<DimCategory, DimCategoryDto>, IDimCategoryService
    {
        public DimCategoryService(IGenericRepository<DimCategory> repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}