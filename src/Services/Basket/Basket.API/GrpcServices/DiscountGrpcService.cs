using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Discount.Grpc.Protos;

namespace Basket.API.GrpcServices
{
    public class DiscountGrpcService
    {
        private readonly DiscountProtoService.DiscountProtoServiceClient _discountProtoServiceClient;
        public DiscountGrpcService(DiscountProtoService.DiscountProtoServiceClient discountProtoServiceClient)
        {
            _discountProtoServiceClient = discountProtoServiceClient ?? throw new ArgumentException(nameof(discountProtoServiceClient));
        }

        public async Task<CouponModel> GetDiscount(string product_name)
        {
            var discountrequest = new GetDiscountRequest { ProductName = product_name };

            return await _discountProtoServiceClient.GetDiscountAsync(discountrequest);
        } 
    }
}
