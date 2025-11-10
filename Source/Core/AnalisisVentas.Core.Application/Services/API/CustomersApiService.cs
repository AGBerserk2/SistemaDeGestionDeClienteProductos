using AnalisisVentas.Core.Application.Interfaces.Services;
using AnalisisVentas.Core.Domain.Entities.API;
using AnalisisVentas.Core.Domain.Interfaces.Api;

namespace AnalisisVentas.Core.Application.Services.Api
{
    public class CustomersApiService : GenericApiService<Customers>, ICustomersApiService
    {
        public CustomersApiService(ICustomersApiRepository apiRepository)
            : base(apiRepository)
        {
        }
    }
}
