
using System;
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class ApplicationUser
    {
        public int ApplicationUserId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(15)]
        public string PhoneNumber { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        [StringLength(20)]
        public string Role { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? MemberId { get; set; }

        public virtual Member Member { get; set; }
    }
}
