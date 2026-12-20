using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PaymentService.UseCases;

namespace PaymentService.Presentation;

public sealed record CreateAccountRequest(Guid UserId);
public sealed record DepositRequest(Guid UserId, decimal Amount);

public static class PaymentsEndpoints
{
    public static WebApplication MapPaymentsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/payments").WithTags("Payments");

        group.MapPost("/accounts", async (
            CreateAccountRequest request,
            PaymentUseCases useCases,
            CancellationToken ct) =>
        {
            if (request.UserId == Guid.Empty)
                return Results.BadRequest(new { error = "UserId cannot be empty." });

            var account = await useCases.CreateAccountAsync(request.UserId, ct);
            return Results.Ok(account);
        })
        .WithName("CreateAccount")
        .WithSummary("Create payment account for user");

        group.MapPost("/accounts/deposit", async (
            DepositRequest request,
            PaymentUseCases useCases,
            CancellationToken ct) =>
        {
            if (request.UserId == Guid.Empty)
                return Results.BadRequest(new { error = "UserId cannot be empty." });

            try
            {
                var account = await useCases.DepositAsync(request.UserId, request.Amount, ct);
                return Results.Ok(account);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("DepositAccount")
        .WithSummary("Deposit funds to user account");

        group.MapGet("/accounts/{userId:guid}", async (
            Guid userId,
            PaymentUseCases useCases,
            CancellationToken ct) =>
        {
            var account = await useCases.GetAccountAsync(userId, ct);
            return account is null ? Results.NotFound() : Results.Ok(account);
        })
        .WithName("GetAccountBalance")
        .WithSummary("Get user account balance");

        return app;
    }
}