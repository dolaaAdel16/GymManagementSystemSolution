using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementBLL.Services.Classes
{
    internal class MemberService : IMemberServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public bool CreateMember(CreateMemberViewModel createdMember)
        {
            try
            {
                //if one of them esists return false
                if (IsPhoneExists(createdMember.Phone) || IsEmailExists(createdMember.Email)) return false;

                //if not add member and return true if added
                var member = _mapper.Map<Member>(createdMember);
                _unitOfWork.GetRpository<Member>().Add(member) ;
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }

        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _unitOfWork.GetRpository<Member>().GetAll();
            if (Members is null || !Members.Any()) return [];

            #region Manual Mapping 01
            //var MemberViewModels = new List<MemberViewModel>();

            //foreach(var Member in Members)
            //{
            //    var memberViewModel = new MemberViewModel()
            //    {
            //        Id = Member.Id,
            //        Name = Member.Name,
            //        Photo = Member.Photo,
            //        Email = Member.Email,
            //        Phone = Member.Phone,
            //        Gender = Member.Gender.ToString()

            //    };
            //    MemberViewModels.Add(memberViewModel);
            #endregion

            var MemberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(Members);
            
            return MemberViewModels;
        }

        public MemberHealthRecordViewModel? GetHealthRecordDetails(int MemberId)
        {
            var MemberHealthRecord = _unitOfWork.GetRpository<HealthRecord>().GetById(MemberId);
            if (MemberHealthRecord is null) return null;

            return _mapper.Map<MemberHealthRecordViewModel>(MemberHealthRecord);
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
            var Member = _unitOfWork.GetRpository<Member>().GetById(MemberId);
            if (Member is null) return null;

            return _mapper.Map<MemberToUpdateViewModel>(Member);
        }

        public MemberViewModel? GetMmemberDetails(int MemberId)
        {
            var Member = _unitOfWork.GetRpository<Member>().GetById(MemberId);
            if (Member is null) return null;

            var viewModel = _mapper.Map<MemberViewModel>(Member);
            // Active Mmembership

            var ActiveMembership = _unitOfWork.GetRpository<Membership>().GetAll(x => x.MemberId == MemberId && x.Status == "Active")
                                                        .FirstOrDefault();
            if (ActiveMembership is not null)
            {
                viewModel.MmebershipStartDate = ActiveMembership.CreatedAt.ToShortDateString();
                viewModel.MmebershipEndDate = ActiveMembership.EndDate.ToShortDateString();

                var plan = _unitOfWork.GetRpository<Plan>().GetById(ActiveMembership.PlanId);
                viewModel.PlanName = plan?.Name;

            }

            return viewModel;
        }

        public bool UpdateMemberDetails(int Id, MemberToUpdateViewModel UpdatedMember)
        {
            try
            {
                if (IsPhoneExists(UpdatedMember.Phone) || IsEmailExists(UpdatedMember.Email)) return false;

                var Member = _unitOfWork.GetRpository<Member>().GetById(Id);
                if (Member is null) return false;
                _mapper.Map(UpdatedMember, Member);
                 _unitOfWork.GetRpository<Member>().Update(Member);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool RemoveMember(int MemberId)
        {
            var MemberRepo = _unitOfWork.GetRpository<Member>();
            var MembershipRepo = _unitOfWork.GetRpository<Membership>();
            var Member = MemberRepo.GetById(MemberId);
            if (Member is null) return false;
            var HasActiveMemberSessions = _unitOfWork.GetRpository<Session>().GetAll(x => x.Id == MemberId && x.StartDate > DateTime.Now).Any();
            if (HasActiveMemberSessions) return false;

            var Memberships = MembershipRepo.GetAll(x => x.MemberId == MemberId);
            try
            {
                if(Memberships.Any())
                {
                    foreach(var membership in Memberships)
                    {
                        MembershipRepo.Delete(membership);
                    }
                }
                MemberRepo.Delete(Member) ;
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        // Helper Methods

        private bool IsPhoneExists(string phone)
        {
            return _unitOfWork.GetRpository<Member>().GetAll(x => x.Phone == phone).Any();
        }
        private bool IsEmailExists(string email)
        {
            return _unitOfWork.GetRpository<Member>().GetAll(x => x.Email == email).Any();
        }
    
    }
}
