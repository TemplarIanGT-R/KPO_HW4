using Microsoft.EntityFrameworkCore;
using PaymentService.Models;
using PaymentService.UseCases;

namespace PaymentService.Infrastructure;

public sealed class AccountRepository(PaymentsDbContext db) : IAccountRepository
{
    public Task<Account?> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        db.Accounts.FirstOrDefaultAsync(x => x.UserId == userId, ct);

    public async Task AddAsync(Account account, CancellationToken ct = default) =>
        await db.Accounts.AddAsync(account, ct);
}