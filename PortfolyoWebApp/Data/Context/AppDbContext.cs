using Microsoft.EntityFrameworkCore;
using PortfolyoWebApp.Data.Entities;
using System.Collections.Generic;

namespace PortfolyoWebApp.Data.Context
{
    // AppDbContext -> EF Core'un veritabanıyla konuşmasını sağlayan ana sınıf.
    // Her entity için bir "DbSet" tanımlarız, EF Core bunlardan otomatik 
    // olarak tablo oluşturur (Code-First yaklaşımı).
    public class AppDbContext : DbContext
    {
        // OnConfiguring -> Veritabanı bağlantı bilgisini burada veriyoruz.
        // Hoca'nın stiline uygun olarak appsettings.json kullanmak yerine 
        // direkt burada tanımlıyoruz (basit ve öğretici olması için).
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "server=.\\SQLEXPRESS;database=PortfolyoWebAppDb;integrated security=true;trustServerCertificate=true");
        }

        // Aşağıdaki her satır, ilgili entity için bir tablo oluşturur.
        // DbSet isimlerini çoğul (plural) yazıyoruz, bu EF Core'da yaygın bir kural.
        public DbSet<About> Abouts { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<ContactInfo> ContactInfos { get; set; }
        public DbSet<Education> Educations { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTechStack> ProjectTechStacks { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<TechStack> TechStacks { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<UserMessage> UserMessages { get; set; }
    }
}