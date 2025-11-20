using Microsoft.EntityFrameworkCore;
using ExpenseSplitter.Models; // if your models are in a folder named Models

namespace ExpenseSplitter.Data
{
    public class ExpenseContext : DbContext
    {
        public ExpenseContext(DbContextOptions<ExpenseContext> options)
            : base(options)
        {
        }

        public DbSet<Expense> Expenses { get; set; }
    }
}
