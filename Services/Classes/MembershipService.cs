using AutoMapper;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Membership;

namespace MVC02.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository membershipRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Member> memberRepo;
        private readonly IPlanRepository planRepo;

        public MembershipService(IMembershipRepository membershipRepo,
                                 IMapper mapper,
                                 IGenericRepository<Member> memberRepo,
                                 IPlanRepository planRepo)
        {
            this.membershipRepo = membershipRepo;
            this.mapper = mapper;
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
        }


        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await membershipRepo.GetAllMembershipsWithMembersAndPlanAsync(ct: ct);
            //Membership -> MembershipViewModel
            var memberShipViewModel = mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
            return memberShipViewModel;
        }

        public async Task<IEnumerable<MemberSelectViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
            //Member -> MemberSelectViewModel
            return mapper.Map<IEnumerable<MemberSelectViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(P => P.IsActive == true, ct);
            //Plan -> PlanSelectListViewModel
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            if (!await memberRepo.AnyAsync(M => M.Id == createMembership.MemberId, ct)) return false;

            var plan = await planRepo.GetByIdAsync(createMembership.PlanId, ct);
            if (plan == null || !plan.IsActive) return false;

            var startDate = createMembership.StartDate ?? DateTime.Now;
            if (startDate < DateTime.Now) return false;

            //Check if the member already has an active membership
            var LatestEndDate = await membershipRepo.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now, ct);
            if (LatestEndDate.HasValue && startDate < LatestEndDate.Value)
                startDate = LatestEndDate.Value;
            
            //Add membership
            var membership = new MemberShip
            {
                MemberId = createMembership.MemberId,
                PlanId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await membershipRepo.AddAsync(membership, ct) > 0;
        }

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var membership = await membershipRepo
                    .GetFirstOrDefault(M => M.Id == membershipId && M.EndDate > DateTime.Now, ct);
            if (membership is null) return false;

            //Logic
            //Status = Upcoming -> Remove From Database
            if (membership.StartDate > DateTime.Now)
            {
                return await membershipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                //Keep It
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                return await membershipRepo.UpdateAsync(ct) > 0;
            }

        }
    }
}
