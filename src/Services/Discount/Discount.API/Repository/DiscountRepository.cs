using Dapper;
using Discount.API.Entities;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Discount.API.Repository
{
    public class DiscountRepository : IDiscountRepository
    {
        private readonly IConfiguration _icf;
        public DiscountRepository(IConfiguration icf)
        {
            _icf = icf ?? throw new ArgumentException(nameof(icf));
        }
        public async Task<Coupon> CreateDiscount(Coupon coupon)
        {
            throw new NotImplementedException();
        }

        public Task<Coupon> DeleteDiscount(string productname)
        {
            throw new NotImplementedException();
        }

        public async Task<Coupon> GetDiscount(string productname)
        {
            using var connection = new NpgsqlConnection(_icf.GetValue<string>(""));

            var coupon = await connection.QueryFirstOrDefaultAsync<Coupon>          //NPG Package for postgree
                        ("SELECT * FROM Coupon WHERE ProductName = @productname", new { ProductName = productname});//Dapper syntax
            
            if(coupon == null)
            {
                return new Coupon { ProductName = "No Discount", Amount = 0, Description = "No Coupon avaliable" };
            }
            return coupon;  
        }

        public Task<Coupon> UpdateDiscount(Coupon coupon)
        {
            throw new NotImplementedException();
        }
    }
}
