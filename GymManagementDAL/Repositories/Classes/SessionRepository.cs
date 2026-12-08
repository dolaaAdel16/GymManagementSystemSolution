using GymManagementDAL.Data.Context;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementDAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session> ,ISessionRepository
    {
        private readonly GymDbContext _context;

        public SessionRepository(GymDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Session> GetAllSessionsWithTrainerAndCategory()
        {
            return _context.Sessions.Include(s => s.Trainer)
                .Include(s => s.Category)
                .ToList();
        }

        public int GetCountOfBookedSlots(int sessionId)
        {
            return _context.Bookings.Count(X => X.SessionId == sessionId);
        }

        public Session? GetSessionsWithTrainerAndCategory(int sessionId)
        {
            return _context.Sessions.Include(X => X.Category)
                                    .Include(X => X.Trainer)
                                    .FirstOrDefault(X => X.Id == sessionId);
        }                         

    }
}
