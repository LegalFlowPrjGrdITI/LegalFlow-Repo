namespace LegalFlow.Core.Middleware;

public class TokenMiddleware
{
    private readonly RequestDelegate _next;

    public TokenMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var token = context.Request.Headers["Authorization"].ToString();
        //Console.WriteLine("--------------------------------------");
        //Console.WriteLine($"TOKEN: {token}");
        //Console.WriteLine("--------------------------------------");

        await _next(context);
    }
}