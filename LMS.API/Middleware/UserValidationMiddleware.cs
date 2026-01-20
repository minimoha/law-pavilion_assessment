using LMS.API.Models;
using LMS.Data.Repositories.Interfaces;
using System.Security.Claims;

namespace LMS.API.Middleware;

public class UserValidationMiddleware
{
    private readonly RequestDelegate _next;

    public UserValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IUserRepository userRepository)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim is null ||
                !int.TryParse(userIdClaim.Value, out var userId))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            var userExists = await userRepository.ExistsByIdAsync(userId);

            if (!userExists)
            {
                await WriteUnauthorized(context, "User does not exist.");
                return;
            }
        }

        await _next(context);
    }

    private static async Task WriteUnauthorized(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        var response = new ApiResponse<object>
        {
            Success = false,
            Message = message
        };
        await context.Response.WriteAsJsonAsync(response);
    }
}
