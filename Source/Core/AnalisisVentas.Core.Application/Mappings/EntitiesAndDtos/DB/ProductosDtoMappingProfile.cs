using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Domain.Entities.DB;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Mappings.EntitiesAndDtos
{
    public class ProductosDtoMappingProfile : Profile
    {
        public ProductosDtoMappingProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap();
        }
    }
}