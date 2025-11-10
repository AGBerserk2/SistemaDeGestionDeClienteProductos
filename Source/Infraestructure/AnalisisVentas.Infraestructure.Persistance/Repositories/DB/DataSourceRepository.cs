using AnalisisVentas.Core.Domain.Entities.DB;
using AnalisisVentas.Core.Domain.Interfaces.DB;
using AnalisisVentas.Infraestructure.Persistance.Context;

namespace AnalisisVentas.Infraestructure.Persistance.Repositories
{
    public class DataSourceRepository : GenericRepository<DataSource>, IDataSourceRepository
    {
        public DataSourceRepository(AppDbContext context) : base(context)
        {
        }
    }
}
