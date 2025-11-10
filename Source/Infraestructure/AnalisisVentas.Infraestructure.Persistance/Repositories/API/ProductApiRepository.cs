using AnalisisVentas.Core.Domain.Entities.Api;
using AnalisisVentas.Core.Domain.Entities.API;
using AnalisisVentas.Core.Domain.Interfaces.Api;
using AnalisisVentas.Infrastructure.Persistence.Repositories.Api;

namespace AnalisisVentas.Infrastructure.Persistance.Repositories.Api
{
    public class ProductApiRepository : ApiRepository<Product>, IProductApiRepository
    {
        public ProductApiRepository(HttpClient httpClient) : base(httpClient) { }
    }
}
