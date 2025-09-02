using AutoMapper;
using mango.Services.CouponAPI.Data;
using mango.Services.CouponAPI.Models;
using mango.Services.CouponAPI.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Azure.Core.HttpHeader;

namespace mango.Services.CouponAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponAPIController : ControllerBase
    {
        private readonly AppDbContext _db;
        private ResponceDTO _responce;
        private readonly IMapper _mapper;
       
        public CouponAPIController(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
            _responce = new ResponceDTO();
        }
        [HttpGet]
        public ResponceDTO Get() {
            try
            {
                IEnumerable<Coupon> objlist = _db.Coupons.ToList();
                _responce.Result = _mapper.Map<IEnumerable<CouponDTO>>( objlist);
             
            }
            catch(Exception e) {
                _responce.isSuccess = false;
                _responce.errmsg = e.Message;
            }
            return _responce;
        }
        [HttpGet]
        [Route("id")]
        public ResponceDTO Get(int id)
        {
            try
            {
                Coupon obj = _db.Coupons.First(u=>u.couponid==id);
                _responce.Result = _mapper.Map<CouponDTO>(obj);
            }
            catch (Exception e) {
                _responce.isSuccess = false;
                _responce.errmsg = e.Message;
            }
            return _responce;
        }
        [HttpGet]
        [Route("GetbyCode/{code}")]
        public ResponceDTO GetbyCode(string code)
        {
            try
            {
                Coupon obj = _db.Coupons.First(u => u.couponcode== code);
                _responce.Result = _mapper.Map<CouponDTO>(obj);
            }
            catch (Exception e)
            {
                _responce.isSuccess = false;
                _responce.errmsg = e.Message;
            }
            return _responce;
        }
        [HttpPost]
       
        public ResponceDTO post([FromBody] CouponDTO coupondto)
        {
            try
            {
                
                Coupon obj = _mapper.Map<Coupon>(coupondto);
                _db.Coupons.Add(obj);
                _db.SaveChanges();
                _responce.Result = _mapper.Map<CouponDTO>(obj);
            }
            catch (Exception e)
            {
                _responce.isSuccess = false;
                _responce.errmsg = e.Message;
            }
            return _responce;
        }
        [HttpPut]

        public ResponceDTO put([FromBody] CouponDTO coupondto)
        {
            try
            {

                Coupon obj = _mapper.Map<Coupon>(coupondto);
                _db.Coupons.Update(obj);
                _db.SaveChanges();
                _responce.Result = _mapper.Map<CouponDTO>(obj);
            }
            catch (Exception e)
            {
                _responce.isSuccess = false;
                _responce.errmsg = e.Message;
            }
            return _responce;
        }
        [HttpDelete]

        public ResponceDTO delete(int id)
        {
            try
            {

                Coupon obj = _db.Coupons.First(u => u.couponid == id);

                _db.Coupons.Remove(obj);
                _db.SaveChanges();
            }
            catch (Exception e)
            {
                _responce.isSuccess = false;
                _responce.errmsg = e.Message;
            }
            return _responce;
        }
    }
}
