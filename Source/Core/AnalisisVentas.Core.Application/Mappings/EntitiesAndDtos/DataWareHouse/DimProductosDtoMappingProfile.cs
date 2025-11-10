using AnalisisVentas.Core.Application.Dto.DataWareHouse;
using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Mappings.EntitiesAndDtos
{
    public class DimProductosDtoMappingProfile : Profile
    {
        public DimProductosDtoMappingProfile()
        {
            CreateMap<DimProduct, DimProductDto>().ReverseMap();
        }
    }
}