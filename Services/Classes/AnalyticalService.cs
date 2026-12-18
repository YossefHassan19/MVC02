using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Analitycal;

namespace MVC02.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IMembershipRepository membershipRepository;
        private readonly ISessionRepository sessionRepository;
        private readonly IPlanRepository planRepository;

        public AnalyticalService(IMemberRepository memberRepository,
                                 ITrainerRepository trainerRepository,
                                 IMembershipRepository membershipRepository,
                                 ISessionRepository sessionRepository,
                                 IPlanRepository planRepository)
        {
            this.memberRepository = memberRepository;
            this.trainerRepository = trainerRepository;
            this.membershipRepository = membershipRepository;
            this.sessionRepository = sessionRepository;
            this.planRepository = planRepository;
        }
        public async Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var activePalns = await planRepository.GetAllAsync(P => P.IsActive);

            return new AnalyticalViewModel
            {
                TotalMembers = await memberRepository.CountAsync(null, ct),
                TotalTrainers = await trainerRepository.CountAsync(null, ct),
                ActiveMembers = await memberRepository
                            .CountAsync(M => M.MemberSubscriptions.Any(S => S.StartDate <= now && S.EndDate > now)),
                UpcomingSessions = await sessionRepository.CountAsync(S => S.StartDate > now),
                OngoingSessions = await sessionRepository.CountAsync(S => S.StartDate <= now && S.EndDate > now),
                CompletedSessions = await sessionRepository.CountAsync(S => S.EndDate <= now),
                ActivePlans = activePalns.Count()
            };
        }
    }
}
