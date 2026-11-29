namespace eCommerce.API.Middlewares;

/// <summary>
/// Middleware that catches unhandled exceptions occurring anywhere in the
/// request pipeline, logs them, and returns a standardized JSON error response.
/// </summary>
public class ExceptionHandlingMiddleWare(RequestDelegate _next,
    ILogger<ExceptionHandlingMiddleWare> _logger,
    IHostEnvironment _env)
{

    /// <summary>
    /// Invokes the next middleware in the pipeline, catching any unhandled
    /// exception and converting it into a 500 Internal Server Error JSON response.
    /// </summary>
    /// <param name="httpContext">The current HTTP context for the request.</param>
    public async Task Invoke(HttpContext httpContext)
    {

        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            _logger.LogError($"{ex.GetType().ToString()} : {ex.Message}");

            if (ex.InnerException != null)
            {
                _logger.LogError($"{ex.InnerException.GetType().ToString()} : {ex.InnerException.Message}");
            }

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(new
            {
                Message = "An unexpected error occurred. Please try again later.",
                Type = ex.GetType().ToString(),
                Detail = _env.IsDevelopment() ? ex.StackTrace : null
            });

        }
    }
}

/// <summary>
/// Provides an extension method for registering <see cref="ExceptionHandlingMiddleWare"/>
/// into the application's request pipeline.
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    /// <summary>
    /// Adds <see cref="ExceptionHandlingMiddleWare"/> to the application's request pipeline.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <returns>The same <see cref="IApplicationBuilder"/> instance, for chaining.</returns>
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleWare>();
        return app;
    }
}