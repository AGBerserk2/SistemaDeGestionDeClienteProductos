using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Application.Interfaces.DB;
using AnalisisVentas.Core.Domain.Entities.DB;
using AnalisisVentas.Core.Domain.Interfaces;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Services.DB
{
    public class CategoryService : GenericService<Category, CategoryDto>, ICategoryService
    {
        public CategoryService(IGenericRepository<Category> repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}