using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Contracts.Persistence;
using Ordering.Application.Exceptions;
using Ordering.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ordering.Application.Features.Orders.Command.UpdateOrder
{
    public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand>
    {
        private readonly IOrderRepository _ior;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateOrderCommandHandler> _logger;

        public UpdateOrderCommandHandler(IOrderRepository ior, IMapper mapper, ILogger<UpdateOrderCommandHandler> logger)
        {
            _ior = ior;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Unit> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)   //"Unit" is default return type of Mediatr
        {
            var orderToUpdate = await _ior.GetByIdAsync(request.Id);

            if (orderToUpdate == null)
            {
                _logger.LogError($"No order found to {request.Id}");
                throw new NotFoundException($"No order found to {request.Id}",request.Id);
            }

            _mapper.Map(request, orderToUpdate, typeof(UpdateOrderCommand), typeof(Order)); //Convert request object from UpdateOrderCommand to Object

            await _ior.UpdateAsync(orderToUpdate);

            _logger.LogInformation($"Order updated for {request.Id}");

            return Unit.Value;
        }
    }
}
