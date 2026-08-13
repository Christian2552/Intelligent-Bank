using Microsoft.EntityFrameworkCore;
using Intelligent_Bank.Models_DB; //path to the models (tables)

namespace Intelligent_Bank
{
    public class BankDbContext : DbContext
    {
        public DbSet<User> user { get; set; }
        public DbSet<Transaction> transactions { get; set; }
        public DbSet<BankAccount> bankaccount { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connectionString = "Server=localhost;Port=3306;Database=intelligent_bank;User=root;Password=12345;";

                optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }
        }
    }
}
