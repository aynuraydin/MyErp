using Microsoft.EntityFrameworkCore;
using MyErp.Entities.AppClass;
using MyErp.Entities.Class;
using MyErp.Entities.DbClass.MyErp.Entities.DbClass;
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
        public DbSet<Malzeme>MaLzemes { get; set; }
        public DbSet<MalzemeGrup> malzemeGrups { get; set; }
        public DbSet<OlcuBırımı> OlcuBirimleri { get; set; }
        public DbSet<ReceteBaslik> ReceteBasliks { get; set; }
        public DbSet<ReceteDetay> ReceteDetays { get; set; }
        //user role eklenecek mi?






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

            // Department - User ilişkisi (1 Department -> N Users)
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Users)
                .WithOne(u => u.Department)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict); // İsteğe göre davranış ekleyebilirsin

            // Title - User ilişkisi (1 Title -> N Users)
            modelBuilder.Entity<Title>()
                .HasMany(t => t.Users)
                .WithOne(u => u.Title)
                .HasForeignKey(u => u.TitleId)
                .OnDelete(DeleteBehavior.Restrict);
            // MalzemeGrup - Malzeme ilişkisi (1 grup -> N malzeme)
            modelBuilder.Entity<MalzemeGrup>()
                .HasMany(mg => mg.Malzemeler)
                .WithOne(m => m.MalzemeGrup)
                .HasForeignKey(m => m.MalzemeGrupId)
                .OnDelete(DeleteBehavior.Restrict);

            // OlcuBırımı - Malzeme ilişkisi (1 birim -> N malzeme)
            modelBuilder.Entity<OlcuBırımı>()
                .HasMany(ob => ob.Malzemeler)
                .WithOne(m => m.OlcuBırımı)
                .HasForeignKey(m => m.OlcuBirimiId)
                .OnDelete(DeleteBehavior.Restrict);
            //Malzeme grup

            modelBuilder.Entity<MalzemeGrup>()
        .        HasMany(mg => mg.Malzemeler)
                .WithOne(m => m.MalzemeGrup)
                .HasForeignKey(m => m.MalzemeGrupId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OlcuBırımı>()
               .HasMany(ob => ob.Malzemeler)
               .WithOne(m => m.OlcuBırımı)
               .HasForeignKey(m => m.OlcuBirimiId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OlcuBırımı>()
                .HasMany(ob => ob.ReceteDetaylari)
                .WithOne(rd => rd.OlcuBırımı)
                .HasForeignKey(rd => rd.OlcuBirimiId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ReceteBaslik>()
              .HasOne(rb => rb.Malzeme)
              .WithMany(m => m.ReceteBasliklari)
              .HasForeignKey(rb => rb.MalzemeId)
              .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReceteBaslik>()
                .HasMany(rb => rb.ReceteDetaylari)
                .WithOne(rd => rd.ReceteBaslik)
                .HasForeignKey(rd => rd.ReceteBaslikId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReceteDetay>()
               .HasOne(rd => rd.ReceteBaslik)
               .WithMany(rb => rb.ReceteDetaylari)
               .HasForeignKey(rd => rd.ReceteBaslikId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ReceteDetay>()
                .HasOne(rd => rd.KullanilanMalzeme)
                .WithMany(m => m.ReceteDetaylari)
                .HasForeignKey(rd => rd.KullanilanMalzemeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReceteDetay>()
                .HasOne(rd => rd.OlcuBırımı)
                .WithMany(ob => ob.ReceteDetaylari)
                .HasForeignKey(rd => rd.OlcuBirimiId)
                .OnDelete(DeleteBehavior.Restrict);



            base.OnModelCreating(modelBuilder);
        }

        public new ResultClass SaveChanges()
        {
            try
            {
                ResultClass result = new ResultClass();
                base.SaveChanges();
                result.Result = true;
                result.AddMessage("Değişiklikler başarıyla kaydedildi.");
                return result;
            }
            catch (Exception ex)
            {
                ResultClass result = new ResultClass();
                result.Result = false;
                result.AddMessage($"Hata oluştu: {ex.Message}");
                return result;
            }
        }
    }
}