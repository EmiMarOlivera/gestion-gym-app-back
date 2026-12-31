using AppLogic.DTOs;
using AppLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;
using WebApi.Security;

namespace WebApi.Endpoints;

public static class MeEndpoints
{
    public const string AccountNotFoundCode = "ACCOUNT_NOT_FOUND";
    public const string AccountDisabledCode = "ACCOUNT_DISABLED";

    public static IEndpointRouteBuilder MapMeEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/me", GetMeAsync)
            .RequireAuthorization(AuthConstants.RequireAccessAsUserPolicy)
            .Produces<CurrentUserDto>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
        return app;
    }

    private static async Task<IResult> GetMeAsync(
        HttpContext http,
        IGetCurrentUser useCase,
        ILogger<GetCurrentUserResult> logger,
        CancellationToken cancellationToken)
    {
        var oid = http.User.GetObjectId();
        if (string.IsNullOrWhiteSpace(oid))
            return Results.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Missing object identifier claim.");

        var result = await useCase.ExecuteAsync(oid, cancellationToken);

        switch (result.Status)
        {
            case GetCurrentUserStatus.Success:
                logger.LogInformation("Login resolved for user {UserId}", result.UserId);
                return Results.Ok(result.User);
            case GetCurrentUserStatus.AccountDisabled:
                logger.LogWarning("Disabled account attempted login: user {UserId}", result.UserId);
                return Problem(StatusCodes.Status403Forbidden, "Account disabled", AccountDisabledCode,
                    "The account is disabled.");
            default:
                return Problem(StatusCodes.Status404NotFound, "Account not found", AccountNotFoundCode,
                    "No account is linked to this identity.");
        }
    }

    private static IResult Problem(int status, string title, string code, string detail) =>
        Results.Problem(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Extensions = { ["code"] = code }
        });
}
