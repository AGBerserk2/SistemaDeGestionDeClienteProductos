using AnalisisVentas.Core.Domain.Entities.Api;
using AnalisisVentas.Core.Domain.Entities.API;
using AnalisisVentas.Core.Domain.Interfaces.Api;
using AnalisisVentas.Infrastructure.Persistence.Repositories.Api;

namespace AnalisisVentas.Infrastructure.Persistance.Repositories.Api
{
    public class OrderDetailsApiRepository : ApiRepository<order_details>, IOrderDetailsApiRepository
    {
        public OrderDetailsApiRepository(HttpClient httpClient) : base(httpClient) { }
    }
}
