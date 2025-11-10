using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Application.Interfaces.Services;
using AnalisisVentas.Core.Domain.Entities.Api;
using AnalisisVentas.Core.Domain.Entities.API;
using AnalisisVentas.Core.Domain.Interfaces.Api;

namespace AnalisisVentas.Core.Application.Services.Api
{
    public class OrdersApiService : GenericApiService<Orders>, IOrdersApiService
    {
        public OrdersApiService(IOrdersApiRepository apiRepository)
            : base(apiRepository)
        {
        }
    }
}
