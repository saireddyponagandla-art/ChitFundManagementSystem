
using System;
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class Payout
    {
        public int PayoutId { get; set; }

        public int AuctionId { get; set; }

        [Required]
        public decimal PayoutAmount { get; set; }

        public DateTime PayoutDate { get; set; }

        [StringLength(30)]
        public string PaymentMode { get; set; }

        [StringLength(100)]
        public string TransactionReference { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        public virtual Auction Auction { get; set; }
    }
}
