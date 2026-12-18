using AutoMapper;
using GymManagement.ViewModels.SessionViewModels;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;

namespace MVC02.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository sessionRepo;
        private readonly IGenericRepository<Trainer> trainerRepo;
        private readonly IMapper mapper;

        public SessionService(ISessionRepository sessionRepo,
                              IGenericRepository<Trainer> trainerRepo,
                              IMapper mapper)
        {
            this.sessionRepo = sessionRepo;
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllAsync(CancellationToken ct = default)
            => mapper.Map<IEnumerable<SessionViewModel>>(await sessionRepo.GetAllWithTrainerAsync(ct));

        public async Task<SessionViewModel?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetWithTrainerAsync(id, ct);
            return session is null ? null : mapper.Map<SessionViewModel>(session);
        }

        public async Task<UpdateSessionViewModel?> GetToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            return session is null || session.StartDate <= DateTime.Now ? null : mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersAsync(CancellationToken ct = default)
            => mapper.Map<IEnumerable<TrainerSelectViewModel>>(await trainerRepo.GetAllAsync(ct));

        private async Task<string?> ValidateScheduleAsync(int trainerId, DateTime start, DateTime end, int? excludeId, CancellationToken ct)
        {
            if (start <= DateTime.Now) return "Start date must be in the future.";
            if (end <= start) return "End date must be after the start date.";
            if (!await trainerRepo.AnyAsync(t => t.Id == trainerId, ct)) return "Please choose an existing trainer.";
            if (await sessionRepo.HasOverlapAsync(trainerId, start, end, excludeId, ct))
                return "This trainer already has a session during that time.";
            return null;
        }

        public async Task<string?> CreateAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var error = await ValidateScheduleAsync(model.TrainerId, model.StartDate, model.EndDate, null, ct);
            if (error is not null) return error;
            var session = mapper.Map<Session>(model);
            session.CreatedAt = session.UpdatedAt = DateTime.Now;
            return await sessionRepo.AddAsync(session, ct) > 0 ? null : "Unable to schedule the session.";
        }

        public async Task<string?> UpdateAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null || session.StartDate <= DateTime.Now) return "Session not found or already started.";
            var error = await ValidateScheduleAsync(model.TrainerId, model.StartDate, model.EndDate, id, ct);
            if (error is not null) return error;
            mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;
            return await sessionRepo.UpdateAsync(ct) > 0 ? null : "Unable to update the session.";
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepo.GetByIdAsync(id, ct);
            if (session is null || session.StartDate <= DateTime.Now) return false;
            return await sessionRepo.DeleteAsync(session, ct) > 0;
        }
    }
}
