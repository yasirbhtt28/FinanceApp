using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace FinanceApp.Models
{
    public class Expense
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Description { get; set; } = null!;
        [Required]
        [Range(0.01, double.MaxValue)]
        public double Amount { get; set; }
        public string Category { get; set; } = null!;
        public DateTime DateTime { get; set; }= DateTime.UtcNow;


    }
}
