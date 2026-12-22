namespace OrdersService.Models
{
    public sealed class Order
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Guid UserId { get; init; }
        public decimal Amount { get; init; }
        public string Description { get; init; } = string.Empty;
        public OrderStatus Status { get; private set; } = OrderStatus.New;
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

        public void MarkFinished()
        {
            if (Status == OrderStatus.Finished) return;
            if (Status != OrderStatus.New)
                throw new InvalidOperationException($"Cannot finish order with status {Status}");
            Status = OrderStatus.Finished;
        }

        public void MarkCancelled()
        {
            if (Status == OrderStatus.Cancelled) return;
            if (Status != OrderStatus.New)
                throw new InvalidOperationException($"Cannot cancel order with status {Status}");
            Status = OrderStatus.Cancelled;
        }
    }
}
