
using System;
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class Member
    {
        public int MemberId { get; set; }

        [Required]
        [StringLength(20)]
        public string MemberCode { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [Phone]
        [StringLength(15)]
        public string PhoneNumber { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(250)]
        public string Address { get; set; }

        [Required]
        public string Village { get; set; }

        [Required]
        public string District { get; set; }

        [Required]
        public string State { get; set; }

        [StringLength(10)]
        public string Pincode { get; set; }

        public DateTime DateJoined { get; set; }

        public bool IsActive { get; set; }
    }
}
