using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Domain.Entities.DB;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Mappings.EntitiesAndDtos
{
    public class OrdersDtoMappingProfile : Profile
    {
        public OrdersDtoMappingProfile()
        {
            CreateMap<Orders, OrdersDto>().ReverseMap();
        }
    }
}