
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ChitFundManagementSystem.Models
{
    public class ChitGroup
    {
        public ChitGroup()
        {
            GroupMembers = new HashSet<GroupMember>();
        }

        public int ChitGroupId { get; set; }

        [Required]
        [StringLength(20)]
        public string GroupCode { get; set; }

        [Required]
        [StringLength(100)]
        public string GroupName { get; set; }

        [Range(1, 100000000)]
        public decimal TotalChitValue { get; set; }

        [Range(1, 10000000)]
        public decimal MonthlyInstallment { get; set; }

        [Range(1, 120)]
        public int DurationMonths { get; set; }

        [Range(1, 1000)]
        public int MaxMembers { get; set; }

        public DateTime StartDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        [StringLength(30)]
        public string GroupJoinKey { get; set; }

        // Assigned group leader
        public int? LeaderGroupMemberId { get; set; }

        // Hashed collection key for the group leader
        [StringLength(200)]
        public string LeaderPaymentKeyHash { get; set; }

        // Navigation property
        public virtual GroupMember Leader { get; set; }

        public virtual ICollection<GroupMember> GroupMembers
        {
            get;
            set;
        }
    }
}
