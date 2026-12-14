namespace LibraryHub.Api.Services;

/// <summary>Перетворює LibraryException у відповідь ProblemDetails.</summary>
public class LibraryExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (LibraryException ex)
        {
            context.Response.StatusCode = ex.StatusCode;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "Порушення правил бібліотеки",
                status = ex.StatusCode,
                detail = ex.Message,
            }, context.RequestAborted);
        }
    }
}
