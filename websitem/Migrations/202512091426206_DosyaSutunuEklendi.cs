namespace websitem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DosyaSutunuEklendi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Portfolyoes", "ProjeDosyasi", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Portfolyoes", "ProjeDosyasi");
        }
    }
}
