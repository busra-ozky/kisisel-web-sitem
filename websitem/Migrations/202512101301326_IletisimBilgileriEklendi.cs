namespace websitem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class IletisimBilgileriEklendi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Anasayfas", "Telefon", c => c.String());
            AddColumn("dbo.Anasayfas", "Adres", c => c.String());
            AddColumn("dbo.Anasayfas", "Email", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Anasayfas", "Email");
            DropColumn("dbo.Anasayfas", "Adres");
            DropColumn("dbo.Anasayfas", "Telefon");
        }
    }
}
