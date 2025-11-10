using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Application.Interfaces.Services;
using AnalisisVentas.Core.Domain.Entities.Api;
using AnalisisVentas.Core.Domain.Entities.API;
using AnalisisVentas.Core.Domain.Interfaces.Api;

namespace AnalisisVentas.Core.Application.Services.Api
{
    public class CategoryApiService : GenericApiService<Category>, ICategoryApiService
    {
        public CategoryApiService(ICategoryApiRepository apiRepository)
            : base(apiRepository)
        {
        }
    }
}
