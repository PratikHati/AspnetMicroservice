using Discount.API.Entities;
using System.Threading.Tasks;

namespace Discount.API.Repository
{
    public interface IDiscountRepository
    {
        Task<Coupon> GetDiscount(string productname);
        Task<Coupon> CreateDiscount(Coupon coupon);
        Task<Coupon> UpdateDiscount(Coupon coupon);
        Task<Coupon> DeleteDiscount(string productname);
    }
}
