using StepPlanner.Domain;

namespace StepPlanner.Entity
{
    public class Step
    {
        public Guid Id { get; private set; } 
        public string Name { get; private set; }
        public int Order { get; private set; }
        public EstimatedTime EstimatedTime { get; private set; }

        private Step() { }


        public Step(string name, int order, EstimatedTime time)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length < 3 || name.Length > 100)
                throw new ArgumentException("Invalid step name");

            Id = Guid.NewGuid();
            Name = name.Trim();
            Order = order;
            EstimatedTime = time;
        }
    }
}
