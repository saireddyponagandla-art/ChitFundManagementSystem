
using System;
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class Auction
    {
        public int AuctionId { get; set; }

        public int ChitGroupId { get; set; }

        public int InstallmentNumber { get; set; }

        public DateTime AuctionDate { get; set; }

        public int? WinnerGroupMemberId { get; set; }

        public decimal TotalCollection { get; set; }

        public decimal BidAmount { get; set; }

        public decimal DividendAmount { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        public virtual ChitGroup ChitGroup { get; set; }

        public virtual GroupMember Winner { get; set; }
    }
}
