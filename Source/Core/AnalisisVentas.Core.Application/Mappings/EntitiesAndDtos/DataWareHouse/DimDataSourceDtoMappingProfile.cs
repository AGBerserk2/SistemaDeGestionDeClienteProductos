using AnalisisVentas.Core.Application.Dto.DataWareHouse;
using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Mappings.EntitiesAndDtos
{
    public class DimDataSourceDtoMappingProfile : Profile
    {
        public DimDataSourceDtoMappingProfile()
        {
            CreateMap<DimDataSource, DimDataSourceDto>().ReverseMap();
        }
    }
}