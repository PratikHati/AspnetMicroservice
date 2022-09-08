using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Application.Features.Orders.Queries.GetOrderList
{
    public class GetOrdersListQuery: IRequest<List<OrdersVm>>       //Dto classes, will create later
    {
        public string UserName { get; set; }

        public GetOrdersListQuery(string user)
        {
            UserName = user;
        }
    }
}
