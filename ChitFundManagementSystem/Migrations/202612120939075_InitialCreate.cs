namespace ChitFundManagementSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Auctions",
                c => new
                    {
                        AuctionId = c.Int(nullable: false, identity: true),
                        ChitGroupId = c.Int(nullable: false),
                        InstallmentNumber = c.Int(nullable: false),
                        AuctionDate = c.DateTime(nullable: false),
                        WinnerGroupMemberId = c.Int(),
                        TotalCollection = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BidAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DividendAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.AuctionId)
                .ForeignKey("dbo.ChitGroups", t => t.ChitGroupId)
                .ForeignKey("dbo.GroupMembers", t => t.WinnerGroupMemberId)
                .Index(t => t.ChitGroupId)
                .Index(t => t.WinnerGroupMemberId);
            
            CreateTable(
                "dbo.ChitGroups",
                c => new
                    {
                        ChitGroupId = c.Int(nullable: false, identity: true),
                        GroupCode = c.String(nullable: false, maxLength: 20),
                        GroupName = c.String(nullable: false, maxLength: 100),
                        TotalChitValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MonthlyInstallment = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DurationMonths = c.Int(nullable: false),
                        MaxMembers = c.Int(nullable: false),
                        StartDate = c.DateTime(nullable: false),
                        Status = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.ChitGroupId);
            
            CreateTable(
                "dbo.GroupMembers",
                c => new
                    {
                        GroupMemberId = c.Int(nullable: false, identity: true),
                        MemberId = c.Int(nullable: false),
                        ChitGroupId = c.Int(nullable: false),
                        JoinedDate = c.DateTime(nullable: false),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.GroupMemberId)
                .ForeignKey("dbo.ChitGroups", t => t.ChitGroupId)
                .ForeignKey("dbo.Members", t => t.MemberId)
                .Index(t => t.MemberId)
                .Index(t => t.ChitGroupId);
            
            CreateTable(
                "dbo.Members",
                c => new
                    {
                        MemberId = c.Int(nullable: false, identity: true),
                        MemberCode = c.String(nullable: false, maxLength: 20),
                        FullName = c.String(nullable: false, maxLength: 100),
                        PhoneNumber = c.String(nullable: false, maxLength: 15),
                        Email = c.String(),
                        Address = c.String(nullable: false, maxLength: 250),
                        Village = c.String(nullable: false),
                        District = c.String(nullable: false),
                        State = c.String(nullable: false),
                        Pincode = c.String(maxLength: 10),
                        DateJoined = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.MemberId);
            
            CreateTable(
                "dbo.Installments",
                c => new
                    {
                        InstallmentId = c.Int(nullable: false, identity: true),
                        ChitGroupId = c.Int(nullable: false),
                        InstallmentNumber = c.Int(nullable: false),
                        DueDate = c.DateTime(nullable: false),
                        InstallmentAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.InstallmentId)
                .ForeignKey("dbo.ChitGroups", t => t.ChitGroupId)
                .Index(t => t.ChitGroupId);
            
            CreateTable(
                "dbo.Payments",
                c => new
                    {
                        PaymentId = c.Int(nullable: false, identity: true),
                        GroupMemberId = c.Int(nullable: false),
                        InstallmentId = c.Int(nullable: false),
                        AmountPaid = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentDate = c.DateTime(nullable: false),
                        PaymentMode = c.String(nullable: false, maxLength: 30),
                        TransactionReference = c.String(maxLength: 100),
                        PaymentStatus = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.PaymentId)
                .ForeignKey("dbo.GroupMembers", t => t.GroupMemberId)
                .ForeignKey("dbo.Installments", t => t.InstallmentId)
                .Index(t => t.GroupMemberId)
                .Index(t => t.InstallmentId);
            
            CreateTable(
                "dbo.Payouts",
                c => new
                    {
                        PayoutId = c.Int(nullable: false, identity: true),
                        AuctionId = c.Int(nullable: false),
                        PayoutAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PayoutDate = c.DateTime(nullable: false),
                        PaymentMode = c.String(maxLength: 30),
                        TransactionReference = c.String(maxLength: 100),
                        Status = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.PayoutId)
                .ForeignKey("dbo.Auctions", t => t.AuctionId)
                .Index(t => t.AuctionId);
            
            CreateTable(
                "dbo.Receipts",
                c => new
                    {
                        ReceiptId = c.Int(nullable: false, identity: true),
                        PaymentId = c.Int(nullable: false),
                        ReceiptNumber = c.String(nullable: false, maxLength: 30),
                        GeneratedDate = c.DateTime(nullable: false),
                        Status = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.ReceiptId)
                .ForeignKey("dbo.Payments", t => t.PaymentId)
                .Index(t => t.PaymentId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Receipts", "PaymentId", "dbo.Payments");
            DropForeignKey("dbo.Payouts", "AuctionId", "dbo.Auctions");
            DropForeignKey("dbo.Payments", "InstallmentId", "dbo.Installments");
            DropForeignKey("dbo.Payments", "GroupMemberId", "dbo.GroupMembers");
            DropForeignKey("dbo.Installments", "ChitGroupId", "dbo.ChitGroups");
            DropForeignKey("dbo.Auctions", "WinnerGroupMemberId", "dbo.GroupMembers");
            DropForeignKey("dbo.Auctions", "ChitGroupId", "dbo.ChitGroups");
            DropForeignKey("dbo.GroupMembers", "MemberId", "dbo.Members");
            DropForeignKey("dbo.GroupMembers", "ChitGroupId", "dbo.ChitGroups");
            DropIndex("dbo.Receipts", new[] { "PaymentId" });
            DropIndex("dbo.Payouts", new[] { "AuctionId" });
            DropIndex("dbo.Payments", new[] { "InstallmentId" });
            DropIndex("dbo.Payments", new[] { "GroupMemberId" });
            DropIndex("dbo.Installments", new[] { "ChitGroupId" });
            DropIndex("dbo.GroupMembers", new[] { "ChitGroupId" });
            DropIndex("dbo.GroupMembers", new[] { "MemberId" });
            DropIndex("dbo.Auctions", new[] { "WinnerGroupMemberId" });
            DropIndex("dbo.Auctions", new[] { "ChitGroupId" });
            DropTable("dbo.Receipts");
            DropTable("dbo.Payouts");
            DropTable("dbo.Payments");
            DropTable("dbo.Installments");
            DropTable("dbo.Members");
            DropTable("dbo.GroupMembers");
            DropTable("dbo.ChitGroups");
            DropTable("dbo.Auctions");
        }
    }
}
