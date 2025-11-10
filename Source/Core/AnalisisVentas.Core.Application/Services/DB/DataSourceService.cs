using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Application.Interfaces.DB;
using AnalisisVentas.Core.Domain.Entities.DB;
using AnalisisVentas.Core.Domain.Interfaces.DB;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Services.DB
{
    public class DataSourceService : GenericService<DataSource, DataSourceDto>, IDataSourceService
    {
        public DataSourceService(IDataSourceRepository context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
