using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Domain.Entities.DB;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Mappings.EntitiesAndDtos
{
    public class DataSourceDtoMappingProfile : Profile
    {
        public DataSourceDtoMappingProfile()
        {
            CreateMap<DataSource, DataSourceDto>().ReverseMap();
        }
    }
}