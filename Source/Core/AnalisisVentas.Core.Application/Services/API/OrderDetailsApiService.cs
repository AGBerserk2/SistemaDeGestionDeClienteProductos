using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Application.Dtos.Api;
using AnalisisVentas.Core.Application.Interfaces.Services;
using AnalisisVentas.Core.Domain.Entities.Api;
using AnalisisVentas.Core.Domain.Entities.API;
using AnalisisVentas.Core.Domain.Interfaces.Api;

namespace AnalisisVentas.Core.Application.Services.Api
{
    public class OrderDetailsApiService : GenericApiService<order_details>, IOrderDetailsApiService
    {
        public OrderDetailsApiService(IOrderDetailsApiRepository apiRepository)
            : base(apiRepository)
        {
        }
    }
}
