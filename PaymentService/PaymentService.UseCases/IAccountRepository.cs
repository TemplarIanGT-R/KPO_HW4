using PaymentService.Models;

namespace PaymentService.UseCases
{
    public interface IAccountRepository
    {
        Task<Account?> GetByUserIdAsync(Guid userId, CancellationToken ct  = default);
        Task AddAsync(Account account, CancellationToken ct = default);
    }
}
