using Basket.API.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Basket.API.Repository
{
    public interface IBasketRepository
    {
        Task<ShoppingCart> GetBasket(string username);

        Task<ShoppingCart> UpdateBasket(ShoppingCart shoppingCart); //we will use username as "key" and shoppingcart as "value"

        Task DaleteBasket(string username);
    }
}
