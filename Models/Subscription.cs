using System.ComponentModel.DataAnnotations;

namespace ButceVeAbonelik.Models
{
    public class Subscription
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Platform adını giriniz.")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "Aylık ücreti giriniz.")]
        public decimal MonthlyFee { get; set; }
        
        [Required(ErrorMessage = "Yenilenme gününü (1-31) giriniz.")]
        public int RenewalDay { get; set; }
        
        public bool IsActive { get; set; } = true;
        public int UserId { get; set; }
    }
}