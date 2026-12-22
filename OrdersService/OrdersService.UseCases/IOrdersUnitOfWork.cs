using OrdersService.Models;

namespace OrdersService.UseCases
{
    public interface IOrdersUnitOfWork
    {
        Task AddOutboxAsync(OutboxMessage message, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
