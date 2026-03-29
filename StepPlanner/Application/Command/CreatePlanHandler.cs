using StepPlanner.Entity;
using StepPlanner.Infrastructure;

namespace StepPlanner.Application.Command
{
    public record CreatePlanCommand(string Name);
    public class CreatePlanHandler
    {
        private readonly IPlanRepository _repo;

        public CreatePlanHandler(IPlanRepository repo)
        {
            _repo = repo;
        }

        public async Task<Plan> Handle(CreatePlanCommand cmd)
        {
            var plan = new Plan(cmd.Name);
            await _repo.AddAsync(plan);
            return plan;
        }
    }
}
