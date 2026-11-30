using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC02.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default)
        {
            return await dbContext.MemberShips.AnyAsync(expression, ct);
        }
    }
}
