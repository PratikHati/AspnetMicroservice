using AutoMapper;
using Discount.Grpc.Entities;
using Discount.Grpc.Protos;
using Discount.Grpc.Repository;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Discount.Grpc.Services
{
    public class DiscountService: DiscountProtoService.DiscountProtoServiceBase
    {
        private readonly IDiscountRepository _idrepo;
        private readonly ILogger<DiscountService> _ilogger;
        private readonly IMapper _mapper;
        public DiscountService(IDiscountRepository idrepo, ILogger<DiscountService> ilogger, IMapper mapper)
        {
            _idrepo = idrepo;
            _ilogger = ilogger;
            _mapper = mapper;
        }

        public override async Task<CouponModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
        {
            var coupon = await _idrepo.GetDiscount(request.ProductName);
            if (coupon == null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, $"Discount not found for {request.ProductName}"));
            }

            _ilogger.LogInformation($"Discount received for {request.ProductName}");
            return _mapper.Map<CouponModel>(coupon);
        }

        public override async Task<CouponModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
        {
            var coupon = _mapper.Map<Coupon>(request.Coupon);

            await _idrepo.CreateDiscount(coupon);

            _ilogger.LogInformation($"Successfully Created discount coupon for {coupon.ProductName}");

            return _mapper.Map<CouponModel>(coupon);
        }

        public override async Task<CouponModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
        {
            var coupon = _mapper.Map<Coupon>(request.Coupon);

            await _idrepo.UpdateDiscount(coupon);

            _ilogger.LogInformation($"Successfully Updated discount coupon for {coupon.ProductName}");

            return _mapper.Map<CouponModel>(coupon);
        }

        public override async Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
        {
            var deleted = await _idrepo.DeleteDiscount(request.ProductName);
            
            var response = new DeleteDiscountResponse
            {
                Success = deleted
            };

            if (response.Success == true)
            {
                _ilogger.LogInformation($"Successfully Deleted discount coupon for {request.ProductName}");
                return response;
            }
            else
            {
                _ilogger.LogInformation($"Deletion unsuccessful discount coupon for {request.ProductName}");
                return response;
            }

        }
    }
}
