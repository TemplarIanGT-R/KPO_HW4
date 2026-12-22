using Event;
using PaymentService.Models;
using PaymentService.UseCases;
using System.Text.Json;

namespace PaymentService.UseCases;

public sealed class PaymentUseCases(IAccountRepository accounts, IPaymentsUnitOfWork uow)
{
    public const string PaymentResultTopic = "payment-result";

    public async Task<Account> CreateAccountAsync(Guid userId, CancellationToken ct = default)
    {
        var existing = await accounts.GetByUserIdAsync(userId, ct);
        if (existing is not null) return existing;

        var account = new Account { UserId = userId };
        await accounts.AddAsync(account, ct);
        await uow.SaveChangesAsync(ct);

        return account;
    }

    public async Task<Account> DepositAsync(Guid userId, decimal amount, CancellationToken ct = default)
    {
        var account = await accounts.GetByUserIdAsync(userId, ct)
            ?? throw new KeyNotFoundException($"Account for user {userId} not found.");

        account.Deposit(amount);
        await uow.SaveChangesAsync(ct);

        return account;
    }

    public Task<Account?> GetAccountAsync(Guid userId, CancellationToken ct = default) =>
        accounts.GetByUserIdAsync(userId, ct);

    public async Task ProcessPaymentRequestAsync(PaymentRequestedEvent evt, CancellationToken ct = default)
    {
        var isNew = await uow.TryStartInboxAsync(evt.MessageId, nameof(PaymentRequestedEvent), ct);
        if (!isNew) return;

        var account = await accounts.GetByUserIdAsync(evt.UserId, ct);

        bool isSuccess;
        string? failureReason = null;

        if (account is null)
        {
            isSuccess = false;
            failureReason = "Account not found.";
        }
        else if (!account.TryWithdraw(evt.Amount))
        {
            isSuccess = false;
            failureReason = "Insufficient funds.";
        }
        else
        {
            isSuccess = true;
        }

        var resultEvt = new PaymentResultEvent(
            MessageId: Guid.NewGuid(),
            OrderId: evt.OrderId,
            UserId: evt.UserId,
            IsSuccess: isSuccess,
            FailureReason: failureReason);

        var outbox = new OutboxMessage
        {
            MessageId = resultEvt.MessageId,
            Topic = PaymentResultTopic,
            EventType = nameof(PaymentResultEvent),
            Payload = JsonSerializer.Serialize(resultEvt)
        };

        await uow.AddOutboxAsync(outbox, ct);
        await uow.CompleteInboxAsync(evt.MessageId, ct);
        await uow.SaveChangesAsync(ct);
    }
}