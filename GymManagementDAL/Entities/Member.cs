using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementDAL.Entities
{
    public class Member : GymUser
    {
      public string? Photo { get; set; }    

      public HealthRecord HealthRecord { get; set; } = null!;   

      public ICollection<Membership> Memberships { get; set; } = null!; 
      public ICollection<Booking> Bookings { get; set; } = null!;
      public ICollection<MemberSessions> MemberSessions { get; set; } = new List<MemberSessions>();

    }
}
