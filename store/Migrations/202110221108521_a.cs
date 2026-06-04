namespace store.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class a : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.sliders", "Caption", c => c.String());
            AlterColumn("dbo.sliders", "altImage", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.sliders", "altImage", c => c.String(nullable: false));
            AlterColumn("dbo.sliders", "Caption", c => c.String(nullable: false));
        }
    }
}
