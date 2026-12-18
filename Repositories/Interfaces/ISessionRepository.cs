using MVC02.Entities;

namespace MVC02.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetWithTrainerAsync(int id, CancellationToken ct = default);
        Task<bool> HasOverlapAsync(int trainerId, DateTime start, DateTime end, int? excludeId = null, CancellationToken ct = default);
    }
}
