namespace websitem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KategoriTablosuEkle : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Kategoris",
                c => new
                    {
                        KategoriID = c.Int(nullable: false, identity: true),
                        KategoriAd = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.KategoriID);
        }
        
        public override void Down()
        {
            DropTable("dbo.Kategoris");
        }
    }
}
