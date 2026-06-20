namespace RabitMqLoader.Models
{
    public class LoaderMessage
    {
        public Guid RequestId { get; init; }

        public DateTime CreatedAt { get; init; }

        public string MachineName { get; init; } = string.Empty;

        public string Source { get; init; } = string.Empty;
    }
}
