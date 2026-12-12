
namespace ChitFundManagementSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMemberToApplicationUser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ApplicationUsers", "MemberId", c => c.Int());
            CreateIndex("dbo.ApplicationUsers", "MemberId");
            AddForeignKey("dbo.ApplicationUsers", "MemberId", "dbo.Members", "MemberId");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ApplicationUsers", "MemberId", "dbo.Members");
            DropIndex("dbo.ApplicationUsers", new[] { "MemberId" });
            DropColumn("dbo.ApplicationUsers", "MemberId");
        }
    }
}
