
using System;

namespace ChitFundManagementSystem.Models
{
    public class GroupMember
    {
        public int GroupMemberId { get; set; }

        public int MemberId { get; set; }

        public int ChitGroupId { get; set; }

        public DateTime JoinedDate { get; set; }

        public string Status { get; set; }

        public virtual Member Member { get; set; }

        public virtual ChitGroup ChitGroup { get; set; }
    }
}
