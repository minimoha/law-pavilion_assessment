using LMS.API.Models;
using LMS.Domain.Exceptions;

namespace LMS.API.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await next(httpContext);
        }
        catch (Exception ex)
        {
            logger.LogError("An unhandled exception occurred: {ExceptionMessage} {Error}", ex.Message, ex);
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    public static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        int statusCode = exception switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            BadRequestException => StatusCodes.Status400BadRequest,
            UnauthorizedException => StatusCodes.Status401Unauthorized,
            ValidationException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Response.StatusCode = statusCode;

        object response;

        if (exception is ValidationException validationException)
        {
            response = ApiResponse<string>.FailureResponse(
                message: validationException.Message,
                errors: validationException.Errors.Select(e => e.ToString()).ToList()
            );
        }
        else if (statusCode == StatusCodes.Status500InternalServerError)
        {
            response = ApiResponse<string>.FailureResponse(
                message: "An unexpected error occurred.",
                errors: new List<string> { exception.Message }
            );
        }
        else
        {
            response = ApiResponse<string>.FailureResponse(
                message: exception.Message
            );
        }

        var jsonResult = System.Text.Json.JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(jsonResult);
    }

}
