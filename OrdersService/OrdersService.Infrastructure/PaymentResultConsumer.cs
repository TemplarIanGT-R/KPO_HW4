using System.Text.Json;
using Confluent.Kafka;
using Event;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrdersService.UseCases;

namespace OrdersService.Infrastructure;

public sealed class PaymentResultConsumer(
    IServiceScopeFactory scopeFactory,
    IConfiguration config,
    ILogger<PaymentResultConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var bootstrap = config["Kafka:BootstrapServers"] ?? "localhost:9092";
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = bootstrap,
            GroupId = "orders-service",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe(PaymentResultTopic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var cr = consumer.Consume(TimeSpan.FromMilliseconds(500));
                if (cr is null)
                {
                    await Task.Delay(200, stoppingToken);
                    continue;
                }

                var evt = JsonSerializer.Deserialize<PaymentResultEvent>(cr.Message.Value);
                if (evt is not null)
                {
                    using var scope = scopeFactory.CreateScope();
                    var useCases = scope.ServiceProvider.GetRequiredService<OrderUseCases>();
                    await useCases.HandlePaymentResultAsync(evt, stoppingToken);
                }

                consumer.Commit(cr);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Orders consumer error");
                await Task.Delay(1000, stoppingToken);
            }
        }
    }

    private const string PaymentResultTopic = "payment-result";
}