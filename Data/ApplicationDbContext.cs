
using KhataBook.Models;
using Microsoft.EntityFrameworkCore;

namespace KhataBook.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Customer> Customers { get; set; } = null!;

        public DbSet<KhataTransaction> Transactions { get; set; } = null!;

        public DbSet<AdminUser> AdminUsers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<Customer>()
                .HasKey(c => c.CustomerId);

            modelBuilder.Entity<KhataTransaction>()
                .HasKey(t => t.TransactionId);

            modelBuilder.Entity<KhataTransaction>()
                .HasOne(t => t.Customer)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<KhataTransaction>()
                .Property(t => t.GivenAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<KhataTransaction>()
                .Property(t => t.ReceivedAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<AdminUser>()
                .HasKey(a => a.AdminId);

            modelBuilder.Entity<AdminUser>()
                .HasIndex(a => a.Username)
                .IsUnique();
        }
    }
}
