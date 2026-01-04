namespace websitem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MesajOkunduGuncellemesi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Iletisims", "Okundu", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Iletisims", "Okundu");
        }
    }
}
