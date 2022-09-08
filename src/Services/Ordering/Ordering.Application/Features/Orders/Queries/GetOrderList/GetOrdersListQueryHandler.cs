using AutoMapper;
using MediatR;
using Ordering.Application.Contracts.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ordering.Application.Features.Orders.Queries.GetOrderList
{
    public class GetOrdersListQueryHandler : IRequestHandler<GetOrdersListQuery, List<OrdersVm>>
    {
        private readonly IOrderRepository _ior;
        private readonly IMapper _map;

        public GetOrdersListQueryHandler(IOrderRepository ior, IMapper map)
        {
            _ior = ior;
            _map = map;
        }

        public async Task<List<OrdersVm>> Handle(GetOrdersListQuery request, CancellationToken cancellationToken)
        {
            var orderlist = await _ior.GetOrdersByUserName(request.UserName);
            return _map.Map<List<OrdersVm>>(orderlist);
        }
    }
}
