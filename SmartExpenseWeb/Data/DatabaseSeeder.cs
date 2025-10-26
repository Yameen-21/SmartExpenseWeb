using Microsoft.EntityFrameworkCore;
using SmartExpenseWeb.Models;
using SmartExpenseWeb.Services;
using System;

namespace SmartExpenseWeb.Data
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(AppDbContext db, PasswordHasher hasher)
        {
            if (await db.Users.AnyAsync()) return;

            var admin = new User
            {
                FullName = "Admin",
                Email = "admin@demo.com",
                Role = UserRole.Admin,
                PasswordHash = hasher.Hash("Admin@123")
            };
            var user = new User
            {
                FullName = "Demo User",
                Email = "user@demo.com",
                Role = UserRole.User,
                PasswordHash = hasher.Hash("User@123")
            };

            db.Users.AddRange(admin, user);
            await db.SaveChangesAsync();

            var food = new Category { Name = "Food", UserId = user.Id };
            var bills = new Category { Name = "Bills", UserId = user.Id };
            var salary = new Category { Name = "Salary", UserId = user.Id };

            db.Categories.AddRange(food, bills, salary);
            await db.SaveChangesAsync();

            db.Transactions.AddRange(
                new Transaction
                {
                    UserId = user.Id,
                    CategoryId = food.Id,
                    Type = TransactionType.Expense,
                    Amount = 18.75m,
                    Date = DateTime.UtcNow.Date.AddDays(-3),
                    Notes = "Lunch"
                },
                new Transaction
                {
                    UserId = user.Id,
                    CategoryId = salary.Id,
                    Type = TransactionType.Income,
                    Amount = 1200m,
                    Date = DateTime.UtcNow.Date.AddDays(-10),
                    Notes = "Salary"
                },
                new Transaction
                {
                    UserId = user.Id,
                    CategoryId = bills.Id,
                    Type = TransactionType.Expense,
                    Amount = 75.20m,
                    Date = DateTime.UtcNow.Date.AddDays(-1),
                    Notes = "Electric Bill"
                }
            );
            await db.SaveChangesAsync();
        }
    }
}
