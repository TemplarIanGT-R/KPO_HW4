using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using OrdersService.UseCases;

namespace OrdersService.Presentation;

public sealed record CreateOrderRequest(Guid UserId, decimal Amount, string Description);

public static class OrdersEndpoints
{
    public static WebApplication MapOrdersEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/orders").WithTags("Orders");

        group.MapPost("", async (
            CreateOrderRequest request,
            OrderUseCases useCases,
            CancellationToken ct) =>
        {
            if (request.UserId == Guid.Empty)
                return Results.BadRequest(new { error = "UserId cannot be empty." });

            try
            {
                var order = await useCases.CreateOrderAsync(
                    request.UserId,
                    request.Amount,
                    request.Description,
                    ct);

                return Results.Created($"/orders/{order.Id}", order);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("CreateOrder")
        .WithSummary("Create a new order (starts async payment)");

        group.MapGet("/{id:guid}", async (
            Guid id,
            OrderUseCases useCases,
            CancellationToken ct) =>
        {
            var order = await useCases.GetOrderAsync(id, ct);
            return order is null ? Results.NotFound() : Results.Ok(order);
        })
        .WithName("GetOrderById")
        .WithSummary("Get order status by ID");

        group.MapGet("", async (
            [FromQuery] Guid userId,
            OrderUseCases useCases,
            CancellationToken ct) =>
        {
            if (userId == Guid.Empty)
                return Results.BadRequest(new { error = "userId query parameter is required." });

            var orders = await useCases.GetUserOrdersAsync(userId, ct);
            return Results.Ok(orders);
        })
        .WithName("GetUserOrders")
        .WithSummary("Get orders list for a user");

        return app;
    }
}