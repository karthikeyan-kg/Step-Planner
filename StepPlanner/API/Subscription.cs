using StepPlanner.Entity;

namespace StepPlanner.API
{
    public class Subscription
    {
        [Subscribe]
        [Topic("PlanUpdated")]
        public Plan OnPlanUpdated([EventMessage] Plan plan) => plan;
    }
}
