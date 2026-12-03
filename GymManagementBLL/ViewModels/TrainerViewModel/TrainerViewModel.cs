using GymManagementDAL.Entities;
using GymManagementDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementBLL.ViewModels.TrainerViewModel
{
    internal class TrainerViewModel
    {
        public int Id { get; set; } 
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? JoinDate { get; set; } 
        public DateOnly? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string Address { get; set; } = null!;
        public Specialities Specialities { get; set; } 

    }
}
