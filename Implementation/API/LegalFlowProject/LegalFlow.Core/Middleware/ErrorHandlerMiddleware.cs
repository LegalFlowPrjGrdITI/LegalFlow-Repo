namespace LegalFlow.Core.Middleware;

//old way
public class ErrorHandlerMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        context.Response.ContentType = "application/json";

        Response<string> response;

        switch (exception)
        {
            case ValidationException ex:
                response = CreateResponse(
                    HttpStatusCode.UnprocessableEntity,
                    ex.Message);
                break;

            case UnauthorizedAccessException ex:
                response = CreateResponse(
                    HttpStatusCode.Unauthorized,
                    ex.Message);
                break;

            case KeyNotFoundException ex:
                response = CreateResponse(
                    HttpStatusCode.NotFound,
                    ex.Message);
                break;

            case DbUpdateException ex:
                response = CreateResponse(
                    HttpStatusCode.BadRequest,
                    ex.InnerException?.Message ?? ex.Message);
                break;

            default:
                response = CreateResponse(
                    HttpStatusCode.InternalServerError,
                    exception.Message);
                break;
        }

        context.Response.StatusCode = (int)response.StatusCode;

        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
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
