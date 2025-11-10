using AnalisisVentas.Core.Domain.Entities.Api;
using AnalisisVentas.Core.Domain.Entities.API;
using AnalisisVentas.Core.Domain.Interfaces.Api;
using AnalisisVentas.Infrastructure.Persistence.Repositories.Api;

namespace AnalisisVentas.Infrastructure.Persistance.Repositories.Api
{
    public class CustomersApiRepository : ApiRepository<Customers>, ICustomersApiRepository
    {
        public CustomersApiRepository(HttpClient httpClient) : base(httpClient) { }
    }


}
