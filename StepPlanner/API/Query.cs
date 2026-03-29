using StepPlanner.Application.Query;
using StepPlanner.Entity;
using StepPlanner.Infrastructure;

namespace StepPlanner.API
{
    public class Query
    {
        public Task<Plan> GetPlan(Guid id, [Service] GetPlanHandler handler)
        {
            return handler.Handle(new GetPlanQuery(id));
        }
    }
}
