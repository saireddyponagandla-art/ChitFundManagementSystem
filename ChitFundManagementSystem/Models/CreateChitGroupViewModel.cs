
using System;
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class CreateChitGroupViewModel
    {
        [Required(ErrorMessage = "Please enter the group name.")]
        [StringLength(100)]
        [Display(Name = "Group Name")]
        public string GroupName { get; set; }

        [Required(ErrorMessage = "Please enter the total chit value.")]
        [Range(typeof(decimal), "1", "100000000",
            ErrorMessage = "Enter a valid total chit value.")]
        [Display(Name = "Total Chit Value")]
        public decimal TotalChitValue { get; set; }

        [Required(ErrorMessage = "Please enter the monthly installment.")]
        [Range(typeof(decimal), "1", "10000000",
            ErrorMessage = "Enter a valid monthly installment.")]
        [Display(Name = "Monthly Installment")]
        public decimal MonthlyInstallment { get; set; }

        [Required(ErrorMessage = "Please enter the duration.")]
        [Range(1, 120,
            ErrorMessage = "Duration must be between 1 and 120 months.")]
        [Display(Name = "Duration (Months)")]
        public int DurationMonths { get; set; }

        [Required(ErrorMessage = "Please enter the maximum members.")]
        [Range(1, 1000,
            ErrorMessage = "Maximum members must be between 1 and 1000.")]
        [Display(Name = "Maximum Members")]
        public int MaxMembers { get; set; }

        [Required(ErrorMessage = "Please select the start date.")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }
    }
}
