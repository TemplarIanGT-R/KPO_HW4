using System;

namespace Event
{
    public sealed record PaymentRequestedEvent(
        Guid MessageId,
        Guid OrderId,
        Guid UserId,
        decimal Amount);
}
