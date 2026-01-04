namespace websitem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IletisimTablosuEklendi : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Iletisims",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(),
                        Mail = c.String(),
                        Konu = c.String(),
                        Mesaj = c.String(),
                        Tarih = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Iletisims");
        }
    }
}
