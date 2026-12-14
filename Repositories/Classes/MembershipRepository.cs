using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC02.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<MemberShip>, IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMembershipsWithMembersAndPlanAsync(Expression<Func<MemberShip, bool>>? exp = null, CancellationToken ct = default)
        {
            //exp is null => no search
                return exp is null ?
                    await dbContext.MemberShips.Include(M => M.Member).Include(P => P.Plan).ToListAsync(ct)
                    :
                    await dbContext.MemberShips.Include(M => M.Member).Include(P => P.Plan).Where(exp).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.MemberShips.Where(M => M.MemberId == memberId && M.EndDate >= now).MaxAsync(M => (DateTime?) M.EndDate, ct);
                
        }
    }
}
