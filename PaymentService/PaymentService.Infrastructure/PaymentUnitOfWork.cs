using Microsoft.EntityFrameworkCore;
using PaymentService.Models;
using PaymentService.UseCases;

namespace PaymentService.Infrastructure;

public sealed class PaymentsUnitOfWork(PaymentsDbContext db) : IPaymentsUnitOfWork
{
    public async Task<bool> TryStartInboxAsync(Guid messageId, string eventType, CancellationToken ct = default)
    {
        var exists = await db.InboxMessages.AnyAsync(x => x.MessageId == messageId, ct);
        if (exists) return false;

        await db.InboxMessages.AddAsync(new InboxMessage
        {
            MessageId = messageId,
            EventType = eventType
        }, ct);

        return true;
    }

    public async Task CompleteInboxAsync(Guid messageId, CancellationToken ct = default)
    {
        var msg = db.InboxMessages.Local.FirstOrDefault(x => x.MessageId == messageId)
            ?? await db.InboxMessages.FirstOrDefaultAsync(x => x.MessageId == messageId, ct);
        if (msg is not null)
            msg.ProcessedAt = DateTimeOffset.UtcNow;
    }

    public async Task AddOutboxAsync(OutboxMessage message, CancellationToken ct = default) =>
        await db.OutboxMessages.AddAsync(message, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}