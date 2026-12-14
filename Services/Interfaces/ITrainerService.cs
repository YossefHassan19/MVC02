using MVC02.ViewModels.Member;
using MVC02.ViewModels.Trainer;

namespace MVC02.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateTraineAsync(int id, TrainerToUpdateViewModel updatedTrainer, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);
    }
}
