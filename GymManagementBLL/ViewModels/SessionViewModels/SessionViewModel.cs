using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementBLL.ViewModels.SessionViewModels
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Category { get; set; } = null!;
        public string TrainerName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public int AvailableSlots { get; set; }

        // Computed Properties 

        public string DateDisplay => $"{StartDate : MM dd, yyyy}";
        public string TimeRangeDisplay => $"{StartDate : hh:mm tt} - {EndDate : hh:mm tt}";

        public TimeSpan Duration => EndDate - StartDate; 

        public string Status
        {
            get
            {
                if (StartDate > DateTime.Now)
                {
                    return "Upcoming";
                }
                else if (EndDate > DateTime.Now && StartDate <= DateTime.Now)
                {
                    return "Ongoing";
                }
                else
                {
                    return "Completed";
                }
            }
        }





    }
}
