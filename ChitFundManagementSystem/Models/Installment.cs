
using System;
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class Installment
    {
        public int InstallmentId { get; set; }

        public int ChitGroupId { get; set; }

        [Required]
        public int InstallmentNumber { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public decimal InstallmentAmount { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        public virtual ChitGroup ChitGroup { get; set; }
    }
}
