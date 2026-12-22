namespace Event
{
    public sealed record PaymentResultEvent(
        Guid MessageId,
        Guid OrderId,
        Guid UserId,
        bool IsSuccess,
        string? FailureReason);
}
