using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC02.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext dbContext;
        //Inject DbContext

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return dbContext.Members.AsNoTracking().Where(M => M.Id == memberId)
                                                   .Select(M => M.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
