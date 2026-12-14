using AutoMapper;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Trainer;

namespace MVC02.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> trainerRepo;
        private readonly IMapper mapper;

        public TrainerService(IGenericRepository<Trainer> trainerRepo,
                              IMapper mapper)
        {
            this.trainerRepo = trainerRepo;
            this.mapper = mapper;
        }
        public async Task<bool> AddAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            //if (await trainerRepo.CheckAnyAsync(t => t.Email == trainer.Email, ct)) return false;
            //if (await trainerRepo.CheckAnyAsync(t => t.Phone == trainer.Phone, ct)) return false;
            //var Trainer = mapper.Map<Trainer>(trainer);
            //var result = await trainerRepo.AddTrainerAsync(Trainer, ct) > 0;
            //return result;

            //Check Email Or Phone Exist Or Not
            if (await trainerRepo.AnyAsync(T => T.Email == createTrainer.Email, ct))
                return false;

            if (await trainerRepo.AnyAsync(T => T.Phone == createTrainer.Phone, ct))
                return false;

            //Create Member
            //CreateMemberViewModel -> Member
            var trainer = mapper.Map<Trainer>(createTrainer);


            var result = await trainerRepo.AddAsync(trainer, ct) > 0;
            return result;

        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var DeleteTrainer = await trainerRepo.GetFirstOrDefault(t => t.Id == id, ct);
            if (DeleteTrainer is null) return false;
            return await trainerRepo.DeleteAsync(DeleteTrainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var Trainer = await trainerRepo.GetAllAsync(ct);
            var TrainerVM = mapper.Map<IEnumerable<TrainerViewModel>>(Trainer);
            return TrainerVM;
        }

        public async Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return null;
            var trainerVM = mapper.Map<TrainerViewModel>(trainer);
            return trainerVM;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return null;
            var trainerVM = mapper.Map<TrainerToUpdateViewModel>(trainer);
            return trainerVM;
        }

        public async Task<bool> UpdateTraineAsync(int id, TrainerToUpdateViewModel updatedTrainer, CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetByIdAsync(id, ct);
            if (trainer is null) return false;
            if (await trainerRepo.AnyAsync(t => t.Email == updatedTrainer.Email && t.Id != id, ct)) return false;
            if (await trainerRepo.AnyAsync(t => t.Phone == updatedTrainer.Phone && t.Id != id, ct)) return false;
            // Update Trainer => Trainer 
            mapper.Map(updatedTrainer, trainer);
            return await trainerRepo.UpdateAsync(ct) > 0;
        }
    }
}
