namespace ChitFundManagementSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGroupJoinKey : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ChitGroups", "GroupJoinKey", c => c.String(maxLength: 30));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ChitGroups", "GroupJoinKey");
        }
    }
}
