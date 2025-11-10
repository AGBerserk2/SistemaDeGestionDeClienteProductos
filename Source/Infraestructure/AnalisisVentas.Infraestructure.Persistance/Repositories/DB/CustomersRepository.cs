using AnalisisVentas.Core.Domain.Entities.DB;
using AnalisisVentas.Core.Domain.Interfaces.DB;
using AnalisisVentas.Infraestructure.Persistance.Context;
namespace AnalisisVentas.Infraestructure.Persistance.Repositories
{
    public class CustomersRepository : GenericRepository<Customers>, ICustomersRepository
    {
        public CustomersRepository(AppDbContext context) : base(context)
        {
        }
    }
}
