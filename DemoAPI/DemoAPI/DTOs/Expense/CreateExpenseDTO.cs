using System.ComponentModel.DataAnnotations;

namespace DemoAPI.DTOs.Expense
{
    public class CreateExpenseDTO
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Range(1, 10000000, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        [Required]
        public DateTime ExpenseDate { get; set; }
    }
}
