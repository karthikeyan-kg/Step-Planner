using HotChocolate.Subscriptions;
using StepPlanner.Application.Command;
using StepPlanner.Entity;

namespace StepPlanner.API
{
    public class Mutation
    {
        public async Task<Plan> CreatePlan(
            string name,
            [Service] CreatePlanHandler handler,
            [Service] ITopicEventSender sender)
        {
            var plan = await handler.Handle(new CreatePlanCommand(name));

            await sender.SendAsync("PlanUpdated", plan);

            return plan;
        }

        public async Task<Plan> AddStep(
            Guid planId,
            string name,
            int order,
            string estimatedTime,
            [Service] AddStepHandler handler,
            [Service] ITopicEventSender sender)
        {
            var plan = await handler.Handle(
                new AddStepCommand(planId, name, order, estimatedTime));

            await sender.SendAsync("PlanUpdated", plan);

            return plan;
        }
    }
}
