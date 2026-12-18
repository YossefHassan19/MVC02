using GymManagement.ViewModels.SessionViewModels;

namespace MVC02.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetToUpdateAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainersAsync(CancellationToken ct = default);
        Task<string?> CreateAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<string?> UpdateAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
