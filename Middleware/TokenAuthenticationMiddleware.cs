public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _validToken;

    public TokenAuthenticationMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _validToken = config["Auth:Token"] ?? "";
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var header = context.Request.Headers["Authorization"].FirstOrDefault();
        var token = header?.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) == true
            ? header.Substring("Bearer ".Length).Trim()
            : null;

            

        if (string.IsNullOrEmpty(token) || token != _validToken)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized. Invalid or missing token." });
            return;
        }

        await _next(context);
    }
}