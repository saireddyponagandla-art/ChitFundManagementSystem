
using System;

namespace ChitFundManagementSystem.Models
{
    public class MyInstallmentViewModel
    {
        public string GroupCode { get; set; }

        public string GroupName { get; set; }

        public int InstallmentNumber { get; set; }

        public DateTime DueDate { get; set; }

        public decimal InstallmentAmount { get; set; }

        public string Status { get; set; }
    }
}
