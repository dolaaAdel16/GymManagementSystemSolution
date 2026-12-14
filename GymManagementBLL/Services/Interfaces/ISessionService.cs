using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementBLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();

        public bool CreateSession(CreateSessionViewModel CreatedSession);

        public UpdateSessionViewModel? GetSessionToUpdate( int SessionId);

        public bool UpdateSession(int SessionId, UpdateSessionViewModel Updatedsession);

        public bool RemoveSession(int SessionId);   

        public SessionViewModel? GetSessionDetails(int sessionId);
    }
}
