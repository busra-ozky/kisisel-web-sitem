namespace websitem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AdminGorselEklendi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Admins", "Gorsel", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Admins", "Gorsel");
        }
    }
}
