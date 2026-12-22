using Microsoft.EntityFrameworkCore;
using OrdersService.Infrastructure;
using OrdersService.UseCases;
using OrdersService.Presentation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrdersUnitOfWork, OrdersUnitOfWork>();
builder.Services.AddScoped<OrderUseCases>();

builder.Services.AddHostedService<OrdersOutboxPublisher>();
builder.Services.AddHostedService<PaymentResultConsumer>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<OrdersDbContext>().Database.Migrate();
}

app.MapOrdersEndpoints();

app.Run();