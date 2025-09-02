namespace mango.Services.CouponAPI.Models.DTO
{
    public class CouponDTO
    {
        public int couponid { get; set; }
        public string couponcode { get; set; }
        public int minamount { get; set; }
        public double discountamount { get; set; }
        public DateTime lastupdated { get; set; }

    }
}
