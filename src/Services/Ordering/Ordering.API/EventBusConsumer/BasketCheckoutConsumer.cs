using AutoMapper;
using EventBus.Messages.Events;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Mvc;
//using MassTransit.Mediator;   //because we want to invoke CheckoutOrderCommand from here so use  MediatR not this
using Microsoft.Extensions.Logging;
using Ordering.Application.Features.Orders.Command.CheckoutOrder;
using System.Threading.Tasks;

namespace Ordering.API.EventBusConsumer
{
    public class BasketCheckoutConsumer : IConsumer<BasketCheckoutEvent>
    {
        private readonly IMediator _mediatr;
        private readonly IMapper _map;
        private readonly ILogger _logger;

        public BasketCheckoutConsumer(IMediator mediatr, IMapper map, ILogger logger)
        {
            _mediatr = mediatr;
            _map = map;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<BasketCheckoutEvent> context)
        {
            var command = _map.Map<CheckoutOrderCommand>(context.Message);

            var result = await _mediatr.Send(command);

            _logger.LogInformation("BasketCheckout received successfully and sent to CheckoutOrderCommand");

            //return Ok(result);
        }
    }
}
