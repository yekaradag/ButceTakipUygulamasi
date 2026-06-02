using System.ComponentModel.DataAnnotations;

namespace ButceVeAbonelik.Models
{
    public class Target
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Hedef adını giriniz.")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "Hedeflenen tutarı giriniz.")]
        public decimal TargetAmount { get; set; }
        
        public decimal CurrentAmount { get; set; } = 0;

        public int UserId { get; set; }
    }
}