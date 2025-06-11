using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace MyErp.Entities.DbClass
{
    public class AppDbContext : DbContext
    {
        // Department verilerini tutacak liste
        public DbSet<Department> Departments { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Title> Titles { get; set; }

        // Veritabanına nasıl bağlanacağımızı söylüyoruz
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=MyErp;Integrated Security=True;Encrypt=False");
        }
    }
}