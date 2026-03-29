namespace StepPlanner.Domain
{
    public class EstimatedTime : IEquatable<EstimatedTime>
    {
        public int TotalMinutes { get; }

        public EstimatedTime()
        {
            
        }
        private EstimatedTime(int minutes)
        {
            if (minutes <= 0 || minutes >= 480)
                throw new ArgumentException("Estimated time must be between 1 and 479 minutes");

            TotalMinutes = minutes;
        }

        public static EstimatedTime FromString(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Invalid time format");

            int total = 0;

            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                if (part.EndsWith("h"))
                    total += int.Parse(part.Replace("h", "")) * 60;
                else if (part.EndsWith("m"))
                    total += int.Parse(part.Replace("m", ""));
            }

            return new EstimatedTime(total);
        }

        public bool Equals(EstimatedTime other)
            => other != null && TotalMinutes == other.TotalMinutes;

        public override bool Equals(object obj) => Equals(obj as EstimatedTime);
        public override int GetHashCode() => TotalMinutes.GetHashCode();
    }
}
