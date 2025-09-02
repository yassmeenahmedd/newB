using mango.Services.CouponAPI.Models.DTO;
using mango.web.Models;

namespace Mango.web.Services.IService
{
    public interface ICouponService
    {
        Task<ResponceDTO?> GetCouponAsync(string couponcode);
        Task<ResponceDTO?> GetAllCouponsAsync();
        Task<ResponceDTO?> GetCouponByIDAsync(int id);
        Task<ResponceDTO?> createCouponAsync(CouponDTO coupondto);
        Task<ResponceDTO?> updateCouponAsync(CouponDTO coupondto);
        Task<ResponceDTO?> deleteCouponAsync(int id);

    }
}
