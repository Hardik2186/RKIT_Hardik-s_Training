using ExpenseManagement.Advanced.ORM.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManagement.Advanced.ORM
{
    internal class ExpenseDbContext : DbContext
    {
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ExpenseClaim> ExpenseClaims { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString =
                "server=127.0.0.1;database=expense_db;user=Admin;password=gs@123;AllowZeroDateTime=True;";

            optionsBuilder.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>()
                .ToTable("Roles");

            modelBuilder.Entity<User>()
                .ToTable("Users");

            modelBuilder.Entity<ExpenseClaim>()
                .ToTable("ExpenseClaims");

            modelBuilder.Entity<Role>()
                .HasKey(r => r.RoleID);

            modelBuilder.Entity<User>()
                .HasKey(u => u.UserID);

            modelBuilder.Entity<ExpenseClaim>()
                .HasKey(e => e.ExpenseID);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleID);

            modelBuilder.Entity<ExpenseClaim>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserID);
        }
    }
}
