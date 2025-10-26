using System.ComponentModel.DataAnnotations;

namespace SmartExpenseWeb.Models
{
    public enum TransactionType { Expense = 1, Income = 2 }

    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [Range(0, 999999999)]
        public decimal Amount { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        [StringLength(255)]
        public string? Notes { get; set; }

        [Required]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
