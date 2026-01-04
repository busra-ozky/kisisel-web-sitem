namespace websitem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AnasayfaResimEkle : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Anasayfas", "Gorsel", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Anasayfas", "Gorsel");
        }
    }
}
