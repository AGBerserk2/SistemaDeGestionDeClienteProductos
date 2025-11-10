using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Domain.Entities.DB;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Mappings.EntitiesAndDtos
{
    public class CustomerDtoMappingProfile : Profile
    {
        public CustomerDtoMappingProfile()
        {
            CreateMap<Customers, CustomersDto>().ReverseMap();
        }
    }
}