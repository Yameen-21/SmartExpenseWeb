using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace SmartExpenseWeb.Models
{
    public class RegisterViewModel
    {
        [Required, StringLength(150)]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = null!;

        [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = null!;
    }

    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        public string? ReturnUrl { get; set; }
    }

    public class DashboardViewModel
    {
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
        public decimal Net => Income - Expense;

        public List<(string Category, decimal Amount)> TopExpenses { get; set; } = new();
        public List<Transaction> Recent { get; set; } = new();
    }
}
