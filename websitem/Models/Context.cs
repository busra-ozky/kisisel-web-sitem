using websitem.Models.Siniflar; // Senin sınıflarının olduğu yer
using System;
using System.Collections.Generic;
using System.Data.Entity; // Bu kütüphane şart!
using System.Linq;
using System.Web;

namespace websitem.Models.Siniflar
{
    public class Context : DbContext
    {
        public Context() : base("Context")
        {
            // Bu satır EF'ye "Veritabanı değişikliğini kontrol etme" der.
            Database.SetInitializer<Context>(null);
        }
        // 👆 EKLEME BİTTİ
        // Burası tablolarımızın veritabanındaki karşılığı
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Anasayfa> Anasayfas { get; set; }
        public DbSet<Ikonlar> Ikonlars { get; set; }
        public DbSet<Yetenekler> Yeteneklers { get; set; }
        public DbSet<Portfolyo> Portfolyoes { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Yorumlar> Yorumlars { get; set; }
        public DbSet<Iletisim> Iletisims { get; set; }
        public DbSet<Kategori> Kategoris { get; set; }
    }
}