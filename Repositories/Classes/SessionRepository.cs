using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;

namespace MVC02.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
        {
            return await dbContext.Sessions.AsNoTracking().Include(s => s.Trainer)
                .OrderBy(s => s.StartDate).ToListAsync(ct);
        }

        public async Task<Session?> GetWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Sessions.AsNoTracking().Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }

        public async Task<bool> HasOverlapAsync(int trainerId, DateTime start, DateTime end, int? excludeId = null, CancellationToken ct = default)
        {
            return await dbContext.Sessions.AnyAsync(s => s.TrainerId == trainerId &&
                (!excludeId.HasValue || s.Id != excludeId.Value) && s.StartDate < end && s.EndDate > start, ct);
        }
    }
}
