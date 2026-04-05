using System.Text.Json;
namespace SpotifyApi.API.Middleware;
public class ExceptionMiddleware {
    private readonly RequestDelegate _next;
    public ExceptionMiddleware(RequestDelegate next) { _next = next; }
    public async Task InvokeAsync(HttpContext ctx) {
        try { await _next(ctx); }
        catch (Exception ex) { ctx.Response.StatusCode = 500; ctx.Response.ContentType = "application/json"; await ctx.Response.WriteAsync(JsonSerializer.Serialize(new { Error = ex.Message })); }
    }
}
