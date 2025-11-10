using AnalisisVentas.Core.Domain.Entities.DataWareHouse;
using AnalisisVentas.Core.Domain.Interfaces.DataWareHouse;
using AnalisisVentas.Infraestructure.Persistance.Context;

namespace AnalisisVentas.Infraestructure.Persistance.Repositories.DataWareHouse
{
    public class DimProductRepository : GenericRepository<DimProduct>, IDimProductRepository
    {
        public DimProductRepository(AppDbContext context) : base(context)
        {
        }
    }
}