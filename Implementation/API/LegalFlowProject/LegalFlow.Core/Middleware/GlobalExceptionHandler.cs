
using LegalFlow.Core.CustomValidationExceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace LegalFlow.Core.Middleware;

//modern way from .NET 8+
public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var response = exception switch
        {
            CustomValidationException ex => new Response<string>
            {
                Succeeded = false,
                StatusCode = HttpStatusCode.UnprocessableEntity,
                Message = "Validation Failed",
                ErrorsBag = ex.Errors
            },

            ValidationException ex => CreateResponse(
                HttpStatusCode.UnprocessableEntity,
                ex.Message),

            UnauthorizedAccessException ex => CreateResponse(
                HttpStatusCode.Unauthorized,
                ex.Message),

            KeyNotFoundException ex => CreateResponse(
                HttpStatusCode.NotFound,
                ex.Message),

            InvalidOperationException ex => CreateResponse(
                HttpStatusCode.BadRequest,
                ex.Message),

            DbUpdateException ex => CreateResponse(
                HttpStatusCode.BadRequest,
                ex.InnerException?.Message ?? ex.Message),

            _ => CreateResponse(
                HttpStatusCode.InternalServerError,
                exception.Message)
        };
        httpContext.Response.StatusCode = (int)response.StatusCode;
        httpContext.Response.ContentType = "application/json";

        await httpContext.Response.WriteAsync(
            JsonSerializer.Serialize(response),
            cancellationToken);

        return true;
    }

    private static Response<string> CreateResponse(
        HttpStatusCode statusCode,
        string message)
    {
        return new Response<string>
        {
            Succeeded = false,
            StatusCode = statusCode,
            Message = message
        };
    }
}