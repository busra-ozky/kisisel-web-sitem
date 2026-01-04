namespace websitem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AdminDetayEklendi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Admins", "AdSoyad", c => c.String());
            AddColumn("dbo.Admins", "Email", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Admins", "Email");
            DropColumn("dbo.Admins", "AdSoyad");
        }
    }
}
