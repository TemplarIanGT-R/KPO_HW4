using Microsoft.EntityFrameworkCore;
using PaymentService.Infrastructure;
using PaymentService.UseCases;
using PaymentService.Presentation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PaymentsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IPaymentsUnitOfWork, PaymentsUnitOfWork>();
builder.Services.AddScoped<PaymentUseCases>();

builder.Services.AddHostedService<PaymentsOutboxPublisher>();
builder.Services.AddHostedService<PaymentRequestConsumer>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<PaymentsDbContext>().Database.Migrate();
}

app.MapPaymentsEndpoints();

app.Run();