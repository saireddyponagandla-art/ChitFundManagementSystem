
using System.Data.Entity;
using ChitFundManagementSystem.Models;

namespace ChitFundManagementSystem.Data
{
    public class SchitpayDbContext : DbContext
    {
        public SchitpayDbContext()
            : base("DefaultConnection")
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<ChitGroup> ChitGroups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<Installment> Installments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Auction> Auctions { get; set; }
        public DbSet<Payout> Payouts { get; set; }
        public DbSet<Receipt> Receipts { get; set; }


        public DbSet<ApplicationUser> ApplicationUsers { get; set; }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {


           
            // Member -> GroupMember
            modelBuilder.Entity<GroupMember>()
                .HasRequired(g => g.Member)
                .WithMany()
                .HasForeignKey(g => g.MemberId)
                .WillCascadeOnDelete(false);

            // ChitGroup -> GroupMember
            modelBuilder.Entity<GroupMember>()
                .HasRequired(g => g.ChitGroup)
                .WithMany(g => g.GroupMembers)
                .HasForeignKey(g => g.ChitGroupId)
                .WillCascadeOnDelete(false);

            // ChitGroup -> Installment
            modelBuilder.Entity<Installment>()
                .HasRequired(i => i.ChitGroup)
                .WithMany()
                .HasForeignKey(i => i.ChitGroupId)
                .WillCascadeOnDelete(false);

            // Payment -> GroupMember
            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.GroupMember)
                .WithMany()
                .HasForeignKey(p => p.GroupMemberId)
                .WillCascadeOnDelete(false);

            // Payment -> Installment
            modelBuilder.Entity<Payment>()
                .HasRequired(p => p.Installment)
                .WithMany()
                .HasForeignKey(p => p.InstallmentId)
                .WillCascadeOnDelete(false);

            // ChitGroup -> Auction
            modelBuilder.Entity<Auction>()
                .HasRequired(a => a.ChitGroup)
                .WithMany()
                .HasForeignKey(a => a.ChitGroupId)
                .WillCascadeOnDelete(false);

            // GroupMember -> Auction (optional winner)
            modelBuilder.Entity<Auction>()
                .HasOptional(a => a.Winner)
                .WithMany()
                .HasForeignKey(a => a.WinnerGroupMemberId)
                .WillCascadeOnDelete(false);

            // Auction -> Payout
            modelBuilder.Entity<Payout>()
                .HasRequired(p => p.Auction)
                .WithMany()
                .HasForeignKey(p => p.AuctionId)
                .WillCascadeOnDelete(false);

            // Payment -> Receipt
            modelBuilder.Entity<Receipt>()
                .HasRequired(r => r.Payment)
                .WithMany()
                .HasForeignKey(r => r.PaymentId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ApplicationUser>()
   .HasOptional(u => u.Member)
   .WithMany()
   .HasForeignKey(u => u.MemberId)
   .WillCascadeOnDelete(false);


            // ChitGroup - Assigned Group Leader relationship
            modelBuilder.Entity<ChitGroup>()
                .HasOptional(g => g.Leader)
                .WithMany()
                .HasForeignKey(g => g.LeaderGroupMemberId)
                .WillCascadeOnDelete(false);


            base.OnModelCreating(modelBuilder);
        }
    }
}
