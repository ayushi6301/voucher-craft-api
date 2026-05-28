using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VoucherAPI.Data;
using VoucherAPI.Models;
using VoucherAPI.DTOs;

namespace VoucherAPI.Controllers
{
   [Authorize] //protecting all methods   
   [ApiController]
   [Route("api/[controller]")]  //creating api url

   //creating controller
   public class VoucherController : ControllerBase
    {
       private readonly AppDbContext _context;
        public VoucherController(AppDbContext context)
        {
            _context = context;
        }

       //creating api methods
        [HttpGet]
        public IActionResult Get()
        {
            var vouchers = _context.vouchers
            .Select(v => new VoucherResponseDTO
                {
                    Id = v.Id,
                    Code = v.Code,
                    Discount = v.Discount,
                    Expiry = v.Expiry
                }).ToList();

            return Ok(vouchers);
        }

        [HttpPost]
        public IActionResult AddVoucher(VoucherCreateDTO dto)
        {
             // 👇 add this temporarily
            Console.WriteLine($"Code received: '{dto.Code}', Length: {dto.Code.Length}");
            Console.WriteLine($"ModelState Valid: {ModelState.IsValid}");
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);  // 👈 catches all validation errors
            }

             var voucher = new Voucher 
            {
                Code = dto.Code,
                Discount = dto.Discount,
                Expiry = dto.Expiry
            };

            _context.vouchers.Add(voucher);
            _context.SaveChanges();
            return Ok(voucher);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateVoucher(int id, VoucherUpdateDTO dto)
        {
            var voucher = _context.vouchers.Find(id);

            if (voucher == null)
            {
                return NotFound("Voucher not found");
            }

             voucher.Code = dto.Code;         // 👈 map from DTO
             voucher.Discount = dto.Discount;
             voucher.Expiry = dto.Expiry;
             _context.SaveChanges();

             return Ok(voucher);      
        }

        [HttpGet("{id}")]
        public IActionResult GetVoucherById(int id)
        {
            var voucher = _context.vouchers.Find(id);

            if (voucher == null)
            {
                return NotFound("Voucher not found");
            }

            var response = new VoucherResponseDTO
            {
                Id = voucher.Id,
                Code = voucher.Code,
                Discount = voucher.Discount,
                Expiry = voucher.Expiry
            };

            return Ok(response);
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteVoucher(int id)
        {
            var voucher = _context.vouchers.Find(id);
        
             if (voucher == null)
            {
                return NotFound("Voucher not found");
            }

            _context.vouchers.Remove(voucher);
            _context.SaveChanges();
           return Ok("Voucher Deleted Successfully");
        }

    }
    
}