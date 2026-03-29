using StepPlanner.Domain;
using StepPlanner.Entity;
using StepPlanner.Infrastructure;

namespace StepPlanner.Application.Command
{
    public record AddStepCommand(Guid PlanId, string Name, int Order, string EstimatedTime);
    public class AddStepHandler
    {
        private readonly IPlanRepository _repo;

        public AddStepHandler(IPlanRepository repo)
        {
            _repo = repo;
        }

        public async Task<Plan> Handle(AddStepCommand cmd)
        {
            var plan = await _repo.GetByIdAsync(cmd.PlanId);

            var time = EstimatedTime.FromString(cmd.EstimatedTime);
            plan.AddStep(cmd.Name, cmd.Order, time);

            await _repo.UpdateAsync(plan);

            return plan;
        }
    }
}
