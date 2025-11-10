using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Domain.Entities.DB;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Mappings.EntitiesAndDtos
{
    public class OrderDetailDtoMappingProfile : Profile
    {
        public OrderDetailDtoMappingProfile()
        {
            CreateMap<order_details, order_detailsDto>().ReverseMap();
        }
    }
}