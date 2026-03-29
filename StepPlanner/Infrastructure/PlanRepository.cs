using Microsoft.EntityFrameworkCore;
using StepPlanner.Entity;

namespace StepPlanner.Infrastructure
{
    public class PlanRepository : IPlanRepository
    {
        private readonly AppDbContext _ctx;

        public PlanRepository(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task AddAsync(Plan plan)
        {
            _ctx.Plans.Add(plan);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Plan plan)
        {
           await _ctx.SaveChangesAsync();
        }

        public async Task<Plan> GetByIdAsync(Guid id)
        {
            return await _ctx.Plans
                .Include(p => p.Steps)
                .FirstAsync(p => p.Id == id);
        }
    }
}
