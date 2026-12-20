using PaymentService.Models;

namespace PaymentService.UseCases
{
    public interface IPaymentsUnitOfWork
    {
        Task<bool> TryStartInboxAsync(Guid messageId, string eventType, CancellationToken ct = default);
        Task CompleteInboxAsync(Guid messageId, CancellationToken ct = default);
        Task AddOutboxAsync(OutboxMessage message, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
