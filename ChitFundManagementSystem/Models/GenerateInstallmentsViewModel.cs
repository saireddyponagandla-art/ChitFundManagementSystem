
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class GenerateInstallmentsViewModel
    {
        [Required(ErrorMessage = "Please select a chit group.")]
        [Display(Name = "Select Chit Group")]
        public int ChitGroupId { get; set; }
    }
}
