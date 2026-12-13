
using System;

namespace ChitFundManagementSystem.Models
{
    public class ReceiptViewModel
    {
        public string ReceiptNumber { get; set; }

        public DateTime GeneratedDate { get; set; }

        public string GroupName { get; set; }

        public decimal AmountPaid { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentMode { get; set; }

        public string TransactionReference { get; set; }

        public string Status { get; set; }
    }
}
