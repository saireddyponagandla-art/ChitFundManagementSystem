namespace ChitFundManagementSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGroupLeaderFields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ChitGroups", "LeaderGroupMemberId", c => c.Int());
            AddColumn("dbo.ChitGroups", "LeaderPaymentKeyHash", c => c.String(maxLength: 200));
            CreateIndex("dbo.ChitGroups", "LeaderGroupMemberId");
            AddForeignKey("dbo.ChitGroups", "LeaderGroupMemberId", "dbo.GroupMembers", "GroupMemberId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ChitGroups", "LeaderGroupMemberId", "dbo.GroupMembers");
            DropIndex("dbo.ChitGroups", new[] { "LeaderGroupMemberId" });
            DropColumn("dbo.ChitGroups", "LeaderPaymentKeyHash");
            DropColumn("dbo.ChitGroups", "LeaderGroupMemberId");
        }
    }
}
