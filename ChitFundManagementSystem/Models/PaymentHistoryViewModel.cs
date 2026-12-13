
using System;

namespace ChitFundManagementSystem.Models
{
    public class PaymentHistoryViewModel
    {
        public string GroupCode { get; set; }

        public string GroupName { get; set; }

        public int InstallmentNumber { get; set; }

        public decimal AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentMode { get; set; }

        public string TransactionReference { get; set; }

        public string PaymentStatus { get; set; }
    }
}
