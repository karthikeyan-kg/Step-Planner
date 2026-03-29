using StepPlanner.Entity;

namespace StepPlanner.Infrastructure
{
    public interface IPlanRepository
    {
        Task AddAsync(Plan plan);
        Task UpdateAsync(Plan plan);
        Task<Plan> GetByIdAsync(Guid id);
    }
}
