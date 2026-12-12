
using System;
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class Receipt
    {
        public int ReceiptId { get; set; }

        public int PaymentId { get; set; }

        [Required]
        [StringLength(30)]
        public string ReceiptNumber { get; set; }

        public DateTime GeneratedDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        public virtual Payment Payment { get; set; }
    }
}
