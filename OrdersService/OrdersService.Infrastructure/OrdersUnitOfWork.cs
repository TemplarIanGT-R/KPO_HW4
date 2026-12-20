using OrdersService.Models;
using OrdersService.UseCases;

namespace OrdersService.Infrastructure;

public sealed class OrdersUnitOfWork(OrdersDbContext db) : IOrdersUnitOfWork
{
    public async Task AddOutboxAsync(OutboxMessage message, CancellationToken ct = default) =>
        await db.OutboxMessages.AddAsync(message, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}