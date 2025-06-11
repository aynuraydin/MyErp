using Microsoft.EntityFrameworkCore;
using MyErp.Entities.Class;
using System.Collections.Generic;

namespace MyErp.Entities.DbClass
{
    public class AppDbContext : DbContext
    {
        // Department verilerini tutacak liste
        public DbSet<Department> Departments { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Title> Titles { get; set; }
        public DbSet<User> Users { get; set; }

        // Veritabanına nasıl bağlanacağımızı söylüyoruz
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=MyErp;Integrated Security=True;Encrypt=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Users)
                .WithOne(u => u.Department)
                .HasForeignKey(u => u.DepartmentId);

            modelBuilder.Entity<Title>()
                .HasMany(t => t.Users)
                .WithOne(u => u.Title)
                .HasForeignKey(u => u.TitleId);

            base.OnModelCreating(modelBuilder);
        }
    }
}