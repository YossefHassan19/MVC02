using MVC02.Entities;

namespace MVC02.Repositories.Interfaces
{
    public interface IPlanInterface
    {
        Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
