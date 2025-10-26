using System.ComponentModel.DataAnnotations;

namespace SmartExpenseWeb.Models
{
    public enum UserRole { Admin = 1, User = 2 }

    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        public UserRole Role { get; set; } = UserRole.User;

        public ICollection<Category> Categories { get; set; } = new List<Category>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
