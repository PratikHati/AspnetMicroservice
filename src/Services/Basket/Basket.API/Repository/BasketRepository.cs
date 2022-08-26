using Basket.API.Entites;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Basket.API.Repository
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDistributedCache _irdc;    //installed in Nuget PM(Radis)
        public BasketRepository(IDistributedCache RadiseCache)
        {
            _irdc = RadiseCache ?? throw new ArgumentException(nameof(RadiseCache));
        }
        public async Task DaleteBasket(string username)
        {
            await _irdc.RemoveAsync(username);
        }

        public async Task<ShoppingCart> GetBasket(string username)
        {
            var BasketJson =await _irdc.GetStringAsync(username);

            if (String.IsNullOrEmpty(BasketJson))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<ShoppingCart>(BasketJson); 
        }

        public async Task<ShoppingCart> UpdateBasket(ShoppingCart shoppingCart)
        {
            await _irdc.SetStringAsync(shoppingCart.UserName, JsonConvert.SerializeObject(shoppingCart));

            return await GetBasket(shoppingCart.UserName);
        }
    }
}
