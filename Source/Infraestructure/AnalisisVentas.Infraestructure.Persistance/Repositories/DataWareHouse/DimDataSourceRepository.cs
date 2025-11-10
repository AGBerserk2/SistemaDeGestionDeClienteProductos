using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using AnalisisVentas.Core.Domain.Interfaces.DataWareHouse;
using AnalisisVentas.Infraestructure.Persistance.Context;

namespace AnalisisVentas.Infraestructure.Persistance.Repositories.DataWareHouse
{
    public class DimDataSourceRepository : GenericRepository<DimDataSource>, IDimDataSourceRepository
    {
        public DimDataSourceRepository(AppDbContext context) : base(context)
        {
        }
    }
}