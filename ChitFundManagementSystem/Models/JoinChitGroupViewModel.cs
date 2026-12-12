
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class JoinChitGroupViewModel
    {
        [Required(ErrorMessage = "Please enter the group joining key.")]
        [StringLength(30)]
        [Display(Name = "Group Joining Key")]
        public string GroupJoinKey { get; set; }
    }
}
