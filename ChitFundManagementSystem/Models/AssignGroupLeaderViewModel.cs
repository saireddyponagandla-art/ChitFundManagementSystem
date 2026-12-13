
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class AssignGroupLeaderViewModel
    {
        [Required(ErrorMessage = "Please select a chit group.")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid chit group.")]
        [Display(Name = "Select Chit Group")]
        public int ChitGroupId { get; set; }

        [Required(ErrorMessage = "Please select a group leader.")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Please select a valid group leader.")]
        [Display(Name = "Select Group Leader")]
        public int LeaderGroupMemberId { get; set; }
    }
}
