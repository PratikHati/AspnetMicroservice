using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Contracts.Infrastructure;
using Ordering.Application.Contracts.Persistence;
using Ordering.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ordering.Application.Features.Orders.Command.CheckoutOrder
{
    public class CheckoutOrderCommandHandler : IRequestHandler<CheckoutOrderCommand, int>
    {
        private readonly IOrderRepository _ior;
        private readonly IMapper _mapper;
        private readonly IEmailService _ies;
        private readonly ILogger<CheckoutOrderCommandHandler> _logger;

        public CheckoutOrderCommandHandler(IOrderRepository ior, IMapper mapper, IEmailService ies, ILogger<CheckoutOrderCommandHandler> logger)
        {
            _ior = ior;
            _mapper = mapper;
            _ies = ies;
            _logger = logger;
        }

        public async Task<int> Handle(CheckoutOrderCommand request, CancellationToken cancellationToken)
        {
            var orderObj = _mapper.Map<Domain.Entities.Order>(request);

            var orderFromRepo = await _ior.AddAsync(orderObj);      //EF addAsync

            _logger.LogInformation($"Order added successfully for {orderFromRepo.Id}");

            await SendEmail(orderFromRepo);

            return orderFromRepo.Id;    
        }

        private async Task SendEmail(Domain.Entities.Order o)
        {
            var email = new Email
            {
                Body="Order crated successfully",
                Subject="Order booking",
                To="pratikhati.work@gmail.com"
            };

            try
            {
                await _ies.SendEmail(email);
            }
            catch(Exception e){
                _logger.LogInformation($"Email was not sent correctly for {o.Id}");
            }
        }
    }
}
