using Microsoft.Extensions.Logging;
using Ordering.Domain.Entities;
using Ordering.Infrastructure.Persistance;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ordering.Infrastructure.Persistence
{
    public class OrderContextSeed
    {
        public static async Task SeedAsync(OrderContext orderContext, ILogger<OrderContextSeed> logger)
        {
            if (!orderContext.Orders.Any()) //if empty
            {
                orderContext.Orders.AddRange(GetPreconfiguredOrders()); //prebuild data
                await orderContext.SaveChangesAsync();
                logger.LogInformation("Seed database associated with context {DbContextName}", typeof(OrderContext).Name);
            }
        }

        private static IEnumerable<Order> GetPreconfiguredOrders()
        {
            return new List<Order>
            {
                new Order() 
                {   UserName = "swn", 
                    FirstName = "Pratik", 
                    LastName = "Hati", 
                    EmailAddress = "pratikhati.work@gmail.com", 
                    AddressLine = "Bhubaneswar", 
                    Country = "India", 
                    TotalPrice = 350 
                }
            };
        }
    }
}