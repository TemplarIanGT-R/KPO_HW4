using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace PaymentService.Infrastructure;

public sealed class PaymentsOutboxPublisher(
    IServiceScopeFactory scopeFactory,
    IConfiguration config,
    ILogger<PaymentsOutboxPublisher> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var bootstrap = config["Kafka:BootstrapServers"] ?? "localhost:9092";
        using var producer = new ProducerBuilder<string, string>(
            new ProducerConfig { BootstrapServers = bootstrap }).Build();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();

                var batch = await db.OutboxMessages
                    .Where(x => x.PublishedAt == default)
                    .OrderBy(x => x.OccurredAt)
                    .Take(20)
                    .ToListAsync(stoppingToken);

                foreach (var msg in batch)
                {
                    try
                    {
                        await producer.ProduceAsync(msg.Topic, new Message<string, string>
                        {
                            Key = msg.MessageId.ToString(),
                            Value = msg.Payload
                        }, stoppingToken);

                        msg.PublishedAt = DateTimeOffset.UtcNow;
                        msg.LastError = null;
                    }
                    catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                    {
                        msg.RetryCount++;
                        msg.LastError = ex.Message.Length <= 500 ? ex.Message : ex.Message[..500];
                        logger.LogError(ex, "Failed to publish outbox message {MessageId}", msg.MessageId);
                    }

                    await db.SaveChangesAsync(stoppingToken);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Payments outbox publish error");
            }

            await Task.Delay(1000, stoppingToken);
        }
    }
}
