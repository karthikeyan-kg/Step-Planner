using StepPlanner.Domain;

namespace StepPlanner.Entity
{
    public class Plan
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<Step> _steps = new();
        public IReadOnlyCollection<Step> Steps => _steps;

        private Plan() { }

        public Plan(string name)
        {
            SetName(name);
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
        }

        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length < 3 || name.Length > 100)
                throw new ArgumentException("Invalid plan name");

            Name = name.Trim();
        }

        public void AddStep(string name, int order, EstimatedTime time)
        {
            _steps.Add(new Step(name, order, time));
        }

        public override bool Equals(object obj)
            => obj is Plan other && Name.Equals(other.Name, StringComparison.OrdinalIgnoreCase);

        public override int GetHashCode()
            => Name.ToLower().GetHashCode();
    }
}
