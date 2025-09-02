using mango.Services.CouponAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace mango.Services.CouponAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Coupon>().HasData(new Coupon { couponcode = "9off", couponid = 1, discountamount = 90, minamount = 20 });
            modelBuilder.Entity<Coupon>().HasData(new Coupon { couponcode = "10off", couponid = 2, discountamount = 70, minamount = 10 });
        }
        public DbSet<Coupon> Coupons { get; set; }
    }

}
