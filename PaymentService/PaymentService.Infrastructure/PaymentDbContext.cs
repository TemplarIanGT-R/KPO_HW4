using Microsoft.EntityFrameworkCore;
using PaymentService.Models;

namespace PaymentService.Infrastructure;

public sealed class PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(b =>
        {
            b.HasKey(x => x.UserId);
            b.Property(x => x.Balance).HasPrecision(18, 2);
        });

        modelBuilder.Entity<InboxMessage>(b =>
        {
            b.HasKey(x => x.MessageId);
            b.HasIndex(x => x.MessageId).IsUnique();
        });

        modelBuilder.Entity<OutboxMessage>(b =>
        {
            b.HasKey(x => x.MessageId);
            b.HasIndex(x => new { x.PublishedAt, x.OccurredAt });
        });
    }
}