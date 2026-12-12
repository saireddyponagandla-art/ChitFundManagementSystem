
using System;
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int GroupMemberId { get; set; }

        public int InstallmentId { get; set; }

        [Required]
        public decimal AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; }

        [Required]
        [StringLength(30)]
        public string PaymentMode { get; set; }

        [StringLength(100)]
        public string TransactionReference { get; set; }

        [StringLength(20)]
        public string PaymentStatus { get; set; }

        public virtual GroupMember GroupMember { get; set; }

        public virtual Installment Installment { get; set; }
    }
}
