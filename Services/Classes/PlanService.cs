using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Plan;

namespace MVC02.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanService(IPlanRepository planRepo,
                            IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IEnumerable<PlanViewModel>> GetPlansAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(null, ct);

            //Cast From Plan => PlanViewModel

            var plansVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description, 
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });
            return plansVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;

            var HasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return null;

            //Plan => EditPlanViewModel
            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };
            return planVM;

        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            //Get Plan from the source 'Database'
            var planDb = await planRepo.GetByIdAsync(id);

            if (planDb is null || !planDb.IsActive) return false;
            var HasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return false;


            //Ready To Update
            //Manual Mapping
            //Update Local
            planDb.Price = plan.Price;
            planDb.Description = plan.Description;
            planDb.DurationDays = plan.DurationDays;
            planDb.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if (result > 0) return true;
            return false;

        }

        public async Task<bool> ToggleActivationStatusAsync(int id, CancellationToken ct = default)
        {
            //Get Plan from the source 'Database'
            var plan = planRepo.GetByIdAsync(id, ct).Result;
            if (plan is null) return false;

            //Check if Plan has any active Memberships
            var HasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships) return false;

            //Toggle Status
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            //Save Changes
            return await planRepo.UpdateAsync(ct) > 0;

        }
    }
}
