using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;

namespace MVC02.Repositories.Classes
{
    public class PlanRepository : IPlanInterface
    {
        private readonly GymDbContext dbContext;

        //Get Database Connection
        public PlanRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default) 
        {
             return await dbContext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {

            return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
