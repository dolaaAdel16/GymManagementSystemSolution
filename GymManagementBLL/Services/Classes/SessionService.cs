using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementBLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SessionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var Sessions = _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory();
            if (Sessions is null || !Sessions.Any()) return [];

            return Sessions.Select(s => new SessionViewModel()
            {
                Id = s.Id,
                Description = s.Description,
                Capacity = s.Capacity,
                StartDate = s.StartDate,
                EndDate = s.EndDate ,
                TrainerName = s.Trainer.Name,
                Category = s.Category.CategoryName,
                AvailableSlots = s.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(s.Id)

            });
        }

        public SessionViewModel? GetSessionDetails(int sessionId)
        {
            var sessions = _unitOfWork.SessionRepository.GetSessionsWithTrainerAndCategory(sessionId);
            if(sessions is null ) return null;
            return new SessionViewModel
            {
                Description = sessions.Description,
                Capacity = sessions.Capacity,
                StartDate = sessions.StartDate,
                EndDate = sessions.EndDate,
                TrainerName = sessions.Trainer.Name,
                Category = sessions.Category.CategoryName,
                AvailableSlots = sessions.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(sessions.Id)   
            };
        }
    }
}
