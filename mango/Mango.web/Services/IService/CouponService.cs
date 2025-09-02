using mango.Services.CouponAPI.Models.DTO;
using mango.web.Models;

namespace Mango.web.Services.IService
{
    public class CouponService : ICouponService
    {
        private readonly IBaseService _baseService;
        public CouponService(IBaseService baseService)//main class that handle any http request
        {
            _baseService=baseService;
        }
        public Task<ResponceDTO?> createCouponAsync(CouponDTO coupondto)
        {
            
        }

        public Task<ResponceDTO?> deleteCouponAsync(int id)
        {
            
        }

        public Task<ResponceDTO?> GetAllCouponsAsync()
        {
            
        }

        public Task<ResponceDTO?> GetCouponAsync(string couponcode)
        {
           
        }

        public Task<ResponceDTO?> GetCouponByIDAsync(int id)
        {
           
        }

        public Task<ResponceDTO?> updateCouponAsync(CouponDTO coupondto)
        {
           
        }
    }
}
