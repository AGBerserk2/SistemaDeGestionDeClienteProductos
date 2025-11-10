using AnalisisVentas.Core.Application.Dto;
using AnalisisVentas.Core.Application.Interfaces.DB;
using AnalisisVentas.Core.Domain.Entities.DB;
using AnalisisVentas.Core.Domain.Interfaces.DB;
using AutoMapper;

namespace AnalisisVentas.Core.Application.Services.DB
{
    public class OrderDetailsService : GenericService<order_details, order_detailsDto>, IOrderDetailsService
    {
        public OrderDetailsService(Iorder_detailsRepository context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}

