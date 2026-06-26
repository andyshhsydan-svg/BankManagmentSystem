using Microsoft.EntityFrameworkCore;

namespace BankManagmentSystem.Models
{
    public class DataContext : DbContext
    {
        public DataContext() { }
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            options.UseSqlServer(config.GetConnectionString("DefaultConnection"));
        }
       
        public  DbSet<Accounts> accounts {  get; set; }
       public DbSet<Transaction> transactions { get; set; }
       public DbSet<Persons> Persons { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Persons>().ToTable("Persons");
            modelBuilder.Entity<Accounts>().ToTable("Accounts");
            modelBuilder.Entity<Transaction>().ToTable("Transactions");

            // رابطه Person → Accounts
            modelBuilder.Entity<Accounts>()
                .HasOne(a => a.Persons)
                .WithMany(p => p.Accounts)
                .HasForeignKey(a => a.PersonId)
                .OnDelete(DeleteBehavior.Cascade);

            // رابطه Account → Transactions
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

        }

    }
}
