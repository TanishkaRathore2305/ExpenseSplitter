using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore; // 👈 Add this at the top

namespace ExpenseSplitter.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a description.")]
        [StringLength(100, ErrorMessage = "Description can't exceed 100 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Please enter an amount.")]
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        [Precision(18, 2)] // 👈 Add this line to specify precision and scale
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Please enter who paid.")]
        public string PaidBy { get; set; }

        [Required(ErrorMessage = "Please enter who shared the expense.")]
        public string SharedWith { get; set; }
    }
}
