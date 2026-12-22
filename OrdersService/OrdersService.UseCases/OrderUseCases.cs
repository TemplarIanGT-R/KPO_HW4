using OrdersService.Models;
using Event;
using System.Text.Json;

namespace OrdersService.UseCases;

public sealed class OrderUseCases(IOrderRepository orders, IOrdersUnitOfWork uow)
{
    public const string PaymentRequestedTopic = "payment-requested";

    public async Task<Order> CreateOrderAsync(
        Guid userId,
        decimal amount,
        string description,
        CancellationToken ct = default)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

        var order = new Order
        {
            UserId = userId,
            Amount = amount,
            Description = description
        };

        var evt = new PaymentRequestedEvent(
            MessageId: Guid.NewGuid(),
            OrderId: order.Id,
            UserId: order.UserId,
            Amount: order.Amount);

        var outbox = new OutboxMessage
        {
            MessageId = evt.MessageId,
            Topic = PaymentRequestedTopic,
            EventType = nameof(PaymentRequestedEvent),
            Payload = JsonSerializer.Serialize(evt)
        };

        await orders.AddAsync(order, ct);
        await uow.AddOutboxAsync(outbox, ct);
        await uow.SaveChangesAsync(ct);

        return order;
    }


    public Task<Order?> GetOrderAsync(Guid orderId, CancellationToken ct = default) =>
        orders.GetByIdAsync(orderId, ct);

    public Task<IReadOnlyList<Order>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default) =>
        orders.GetByUserIdAsync(userId, ct);

    public async Task HandlePaymentResultAsync(PaymentResultEvent evt, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(evt.OrderId, ct);
        if (order is null) return;

        if (evt.IsSuccess)
            order.MarkFinished();
        else
            order.MarkCancelled();

        await uow.SaveChangesAsync(ct);
    }
}