namespace PaymentService.Models
{
    public sealed class InboxMessage
    {
        public Guid MessageId { get; init; }
        public string EventType { get; init; } = string.Empty;
        public DateTimeOffset ReceivedAt { get; init; } = DateTimeOffset.UtcNow;
        public DateTimeOffset ProcessedAt { get; set; }
    };
}
