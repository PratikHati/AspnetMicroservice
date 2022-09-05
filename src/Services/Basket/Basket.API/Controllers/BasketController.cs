using Basket.API.Entites;
using Basket.API.GrpcServices;
using Basket.API.Repository;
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

        public BasketController(IBasketRepository ibr, DiscountGrpcService dgs)
        {
            _ibr = ibr ?? throw new ArgumentException(nameof(ibr));
            _dgs = dgs ?? throw new ArgumentException(nameof(dgs));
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
    }
}
