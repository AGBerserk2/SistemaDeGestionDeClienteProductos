using AnalisisVentas.Core.Application.Dto.DataWareHouse;
using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Mappings.EntitiesAndDtos
{
    public class DimCustomerDtoMappingProfile : Profile
    {
        public DimCustomerDtoMappingProfile()
        {
            CreateMap<DimCustomer, DimCustomerDto>().ReverseMap();
        }
    }
}