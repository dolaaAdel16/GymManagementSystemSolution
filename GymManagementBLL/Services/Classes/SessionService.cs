using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace GymManagementBLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public bool CreateSession(CreateSessionViewModel CreatedSession)
        {
            try
            {
                // Check if Trainer exists
                if (!IsTrainerExists(CreatedSession.TrainerId)) return false;

                // Check if Category exists
                if (!IsCategoryExists(CreatedSession.CategoryId)) return false;

                // Check if StartDate is before EndDate
                if (!IsDateTimeValid(CreatedSession.StartDate, CreatedSession.EndDate)) return false;

                if (CreatedSession.Capacity > 25 || CreatedSession.Capacity < 0) return false;

                var sessionEntity = _mapper.Map<Session>(CreatedSession);
                _unitOfWork.GetRpository<Session>().Add(sessionEntity);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Createing Session Failed : + {ex.Message}");
                return false; 
            }
        }

        public UpdateSessionViewModel? GetSessionToUpdate(int SessionId)
        {
            var Session = _unitOfWork.SessionRepository.GetById(SessionId);
            if (!IsSessionValidToUpdate(Session)) return null;

            return _mapper.Map<UpdateSessionViewModel>(Session);
        }

        public bool UpdateSession(int SessionId, UpdateSessionViewModel UpdatedSession)
        {
            try
            {
                var Session = _unitOfWork.SessionRepository.GetById(SessionId);
                if (!IsSessionValidToUpdate(Session!)) return false;
                if (!IsTrainerExists(UpdatedSession.TrainerId)) return false;
                if (!IsDateTimeValid(UpdatedSession.StartDate, UpdatedSession.EndDate)) return false;

                _mapper.Map(UpdatedSession, Session);
                Session!.UpdatedAt = DateTime.Now;
                _unitOfWork.GetRpository<Session>().Update(Session);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Createing Session Failed : + {ex.Message}");
                return false;
            }
        }

        public bool RemoveSession(int SessionId)
        {
            var Session = _unitOfWork.SessionRepository.GetById(SessionId);
            if (!IsSessionValidToRemove(Session!)) return false;

            _unitOfWork.SessionRepository.Delete(Session!);
            return _unitOfWork.SaveChanges() > 0;
        }

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var Sessions = _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory();
            if (Sessions is null || !Sessions.Any()) return [];

            var MappedSessions = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(Sessions);
            foreach (var session in MappedSessions)
            {
                session.AvailableSlots = session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id);
            }
            return MappedSessions;
        }

        public SessionViewModel? GetSessionDetails(int sessionId)
        {
            var sessions = _unitOfWork.SessionRepository.GetSessionsWithTrainerAndCategory(sessionId);
            if(sessions is null ) return null;
            var MappedSession = _mapper.Map<Session, SessionViewModel>(sessions);
            MappedSession.AvailableSlots = MappedSession.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(sessionId);
            return MappedSession;
        }

        // Helper Methods
        private bool IsTrainerExists(int Trainerid)
        {
            return _unitOfWork.GetRpository<Trainer>().GetById(Trainerid) is not null;
        }

        private bool IsCategoryExists(int CategoryId)
        {
            return _unitOfWork.GetRpository<Category>().GetById(CategoryId) is not null;
        }

        private bool IsDateTimeValid(DateTime StartDate , DateTime EndDate)
        {
            return StartDate < EndDate;
        }

        private bool IsSessionValidToUpdate (Session session)
        {
            if(session is null) return false;

            if (session.EndDate < DateTime.Now) return false;

            if (session.StartDate <= DateTime.Now) return false;

            var HasActiveBookings = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
            if (HasActiveBookings) return false;

            return true;
        }

        public bool IsSessionValidToRemove(Session Session)
        {

            if (Session is null) return false;

            if (Session.EndDate > DateTime.Now && Session.StartDate <= DateTime.Now) return false;

            if (Session.StartDate > DateTime.Now) return false;

            var HasActiveBookings = _unitOfWork.SessionRepository.GetCountOfBookedSlots(Session.Id) > 0;
            if (HasActiveBookings) return false;

            return true;
        }

        
    }
}
