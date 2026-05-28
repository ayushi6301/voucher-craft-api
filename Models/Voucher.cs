namespace VoucherAPI.Models
{
    public class Voucher
    {
        public int Id { get; set;}
        public string Code{get; set;} = string.Empty;
        public decimal Discount{get; set;}
        public  DateTime Expiry {get; set;}
    }
    
}