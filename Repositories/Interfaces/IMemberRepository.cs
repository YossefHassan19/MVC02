using MVC02.Entities;
using System.Linq.Expressions;

namespace MVC02.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Member entity, CancellationToken ct = default);
        Task<bool> CheckEmailPhoneAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
        Task<Member?> GetFirstOrDefult(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
    }
}
