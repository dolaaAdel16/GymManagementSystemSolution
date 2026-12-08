using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementDAL.Entities
{
    public class MemberSessions : GymUser
    {
        public Member Member { get; set; } = null!;
        public int MemberId { get; set; }   

        public Session Session { get; set; } = null!;

        public int SessionId { get; set; }  
    }
}
