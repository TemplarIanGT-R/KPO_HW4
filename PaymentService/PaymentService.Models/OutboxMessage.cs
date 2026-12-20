namespace PaymentService.Models
{
    public sealed class OutboxMessage
    {
        public Guid MessageId { get; init; } = Guid.NewGuid();
        public string Topic { get; init; } = string.Empty;
        public string EventType { get; init; } = string.Empty;
        public string Payload { get; init; } = string.Empty;
        public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
        public DateTimeOffset PublishedAt { get; set; }
        public int RetryCount { get; set; }
        public string? LastError { get; set; }
    }
}
