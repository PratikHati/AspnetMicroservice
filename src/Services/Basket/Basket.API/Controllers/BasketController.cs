using AutoMapper;
using Basket.API.Entites;
using Basket.API.GrpcServices;
using Basket.API.Repository;
using EventBus.Messages.Events;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Basket.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class BasketController : ControllerBase
    {
        private readonly IBasketRepository _ibr;
        private readonly DiscountGrpcService _dgs;
        private readonly IMapper _imap;
        private readonly IPublishEndpoint _ipubmass;

        public BasketController(IBasketRepository ibr, DiscountGrpcService dgs, IMapper imap, IPublishEndpoint ipubmass)
        {
            _ibr = ibr;
            _dgs = dgs;
            _imap = imap;
            _ipubmass = ipubmass;
        }

        [HttpGet("{username}", Name = "GetBasket")]
        [ProducesResponseType(typeof(ShoppingCart), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ShoppingCart>> GetBasket(string username)
        {
            var obj = await _ibr.GetBasket(username);

            return Ok(obj ?? new ShoppingCart(username));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ShoppingCart), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ShoppingCart>> UpdateBasket(ShoppingCart cart)
        { 
            foreach(var item in cart.Items)
            {
                //item.ProductName
                var coupon = await _dgs.GetDiscount(item.ProductName);  //get coupon info from Discount.grpc
                item.Price -= coupon.Amount;    //apply discount
            }

            var obj = await _ibr.UpdateBasket(cart);

            if(obj != null)
                return Ok(obj);
            return NotFound();
        }


        [HttpDelete("{username}", Name = "DeleteBasket")]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<ShoppingCart>> DeleteBasket(string username)
        {
            await _ibr.DaleteBasket(username);
            return Ok();
        }

        [HttpPost]
        [Route("[action]")]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.Accepted)]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.BadRequest)]

        public async Task<IActionResult> Checkout([FromBody] BasketCheckout basketCheckout)
        {
            //get basket from redis
            var basket = await _ibr.GetBasket(basketCheckout.UserName);

            if(basket == null)
            {
                return BadRequest();
            }

            //create basketcheckout event using mapper
            var eventMesage = _imap.Map<BasketCheckoutEvent>(basketCheckout);

            //Update price
            eventMesage.TotalPrice = basket.TotalPrice; //Not needed as auto mapper 

            //send/publish to rabit mq
            await _ipubmass.Publish(eventMesage);

            //remove basket from redis
            await _ibr.DaleteBasket(basketCheckout.UserName);

            return Accepted();
        }
    }
}
