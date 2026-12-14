using MVC02.Entities;
using System.Linq.Expressions;

namespace MVC02.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMembershipsWithMembersAndPlanAsync(Expression<Func<MemberShip, bool>>? exp = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId,DateTime now, CancellationToken ct = default);
    }
}
