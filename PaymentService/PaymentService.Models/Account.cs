namespace PaymentService.Models
{
    public sealed class Account
    {
        public Guid UserId { get; init; }
        public decimal Balance { get; private set; }
        public DateTimeOffset UpdateAt { get; private set; } = DateTimeOffset.UtcNow;

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));
            Balance += amount;
            UpdateAt = DateTimeOffset.UtcNow;
        }

        public bool TryWithdraw(decimal amount)
        {
            if (amount <= 0) 
                throw new ArgumentOutOfRangeException(nameof(amount));
            if (Balance < amount) return false;
            Balance -= amount;
            UpdateAt = DateTimeOffset.UtcNow;
            return true;
        }
    }
}
