using System.ComponentModel.DataAnnotations;

namespace VoucherAPI.DTOs
{
    public class VoucherCreateDTO   //for POST requests
    {
        [Required(ErrorMessage = "Code is required")]
        [MinLength(3, ErrorMessage = "Code must be at least 3 characters")]
        [MaxLength(20, ErrorMessage = "Code cannot exceed 20 characters")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Discount is required")]
        [Range(1, 100, ErrorMessage = "Discount must be between 1 and 100")]
        public decimal Discount { get; set; }

        [Required(ErrorMessage = "Expiry is required")]
        public DateTime Expiry { get; set; } 
    }

    public class VoucherUpdateDTO
    {
        [Required(ErrorMessage = "Code is required")]
        [MinLength(3, ErrorMessage = "Code must be at least 3 characters")]
        [MaxLength(20, ErrorMessage = "Code cannot exceed 20 characters")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Discount is required")]
        [Range(1, 100, ErrorMessage = "Discount must be between 1 and 100")]
        public decimal Discount { get; set; }

        [Required(ErrorMessage = "Expiry is required")]
        public DateTime Expiry { get; set; }
}
    

    public class VoucherResponseDTO
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public decimal Discount { get; set; }
        public DateTime Expiry { get; set; }
    }
}