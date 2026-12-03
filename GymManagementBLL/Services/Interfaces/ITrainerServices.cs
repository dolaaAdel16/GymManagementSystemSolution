using GymManagementBLL.ViewModels.MemberViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementBLL.Services.Interfaces
{
    internal interface ITrainerServices
    {
        IEnumerable<MemberViewModel> GetAllTrainers();

        bool CreateMember(CreateMemberViewModel createdMember);

        MemberViewModel? GetTrainerDetails(int trainerId);

        MemberHealthRecordViewModel? GetHealthRecordDetails(int trainerId);

        MemberToUpdateViewModel? GetMemberToUpdate(int trainerId);

        //bool UpdateMemberDetails(int Id, MemberToUpdateViewModel UpdatedMember);

        bool RemoveMember(int trainerId);
    }
}
