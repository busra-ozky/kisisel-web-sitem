namespace websitem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Kurulum : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Admins",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        KullaniciAdi = c.String(),
                        Sifre = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Anasayfas",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ProfilYazisi = c.String(),
                        Isim = c.String(),
                        Unvan = c.String(),
                        Aciklama = c.String(),
                        Iletisim = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Blogs",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Baslik = c.String(),
                        Icerik = c.String(),
                        Tarih = c.DateTime(nullable: false),
                        Gorsel = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Yorumlars",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        KullaniciAdi = c.String(),
                        Mail = c.String(),
                        Yorum = c.String(),
                        Tarih = c.DateTime(nullable: false),
                        Onay = c.Boolean(nullable: false),
                        BlogID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Blogs", t => t.BlogID, cascadeDelete: true)
                .Index(t => t.BlogID);
            
            CreateTable(
                "dbo.Ikonlars",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Ikon = c.String(),
                        Link = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Portfolyoes",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ProjeAdi = c.String(),
                        Gorsel = c.String(),
                        Aciklama = c.String(),
                        Link = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Yeteneklers",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Yetenek = c.String(),
                        Derece = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Yorumlars", "BlogID", "dbo.Blogs");
            DropIndex("dbo.Yorumlars", new[] { "BlogID" });
            DropTable("dbo.Yeteneklers");
            DropTable("dbo.Portfolyoes");
            DropTable("dbo.Ikonlars");
            DropTable("dbo.Yorumlars");
            DropTable("dbo.Blogs");
            DropTable("dbo.Anasayfas");
            DropTable("dbo.Admins");
        }
    }
}
