using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementDAL.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        IEnumerable<Session> GetAllSessionsWithTrainerAndCategory();

        public int GetCountOfBookedSlots(int sessionId);

        public Session? GetSessionsWithTrainerAndCategory(int sessionId);
    }
}
