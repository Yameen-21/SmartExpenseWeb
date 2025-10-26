using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartExpenseWeb.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a category name")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public int UserId { get; set; }

        // Navigation property
        public User? User { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
