using System.ComponentModel.DataAnnotations;

namespace mango.Services.CouponAPI.Models
{
    public class Coupon
    {
        [Key]
        public int couponid { get; set; }
        [Required]
        public string couponcode { get; set; }
        [Required]
        public int minamount { get; set; }
        public double discountamount { get; set; }
    }
}
