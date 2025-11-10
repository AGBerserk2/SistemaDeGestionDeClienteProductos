using AnalisisVentas.Core.Domain.Entities.DB;
using AnalisisVentas.Core.Domain.Interfaces.DB;
using AnalisisVentas.Infraestructure.Persistance.Context;

namespace AnalisisVentas.Infraestructure.Persistance.Repositories
{
    public class order_detailsRepository : GenericRepository<order_details>, Iorder_detailsRepository
    {
        public order_detailsRepository(AppDbContext context) : base(context)
        {
        }
    }
}

