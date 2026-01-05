namespace WebBanHangOnline.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateNews : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.tb_News", "Alias", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.tb_News", "Alias");
        }
    }
}
