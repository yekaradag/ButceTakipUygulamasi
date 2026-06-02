using System.ComponentModel.DataAnnotations;

namespace ButceVeAbonelik.Models
{
    public class Expense
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Lütfen harcama adını giriniz.")]
        public string Title { get; set; }
        
        [Required(ErrorMessage = "Lütfen tutarı giriniz.")]
        public decimal Amount { get; set; }
        
        public string Category { get; set; }
        
        public DateTime Date { get; set; } = DateTime.Now;
        public int UserId { get; set; }
    }
}