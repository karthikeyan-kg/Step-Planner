using StepPlanner.Entity;
using StepPlanner.Infrastructure;

namespace StepPlanner.Application.Query
{
    public record GetPlanQuery(Guid Id);

    public class GetPlanHandler
    {
        private readonly IPlanRepository _repo;

        public GetPlanHandler(IPlanRepository repo)
        {
            _repo = repo;
        }

        public async Task<Plan> Handle(GetPlanQuery query)
        {
            return await _repo.GetByIdAsync(query.Id);
        }
    }
}
