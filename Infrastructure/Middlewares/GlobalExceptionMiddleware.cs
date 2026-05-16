using System.Net;
using System.Text.Json;

namespace PurchaseApp.Infrastructure.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _env;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // 1. Log the exception
            _logger.LogError(ex, "An unhandled exception has occurred: {Message}", ex.Message);

            // 2. Handle the response
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Check if the request is an AJAX request
        bool isAjaxRequest = context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" || 
                             context.Request.Headers["Accept"].ToString().Contains("application/json");

        if (isAjaxRequest)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = _env.IsDevelopment()
                ? new 
                  { 
                      StatusCode = context.Response.StatusCode, 
                      Message = exception.Message, 
                      Details = exception.StackTrace 
                  }
                : new 
                  { 
                      StatusCode = context.Response.StatusCode, 
                      Message = "An internal server error occurred. Please try again later.",
                      Details = (string?)null
                  };

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
        }
        else
        {
            // For standard browser requests, redirect to the Error page
            // We can also store the error message in TempData if needed, 
            // but standard MVC practice is to redirect to /Home/Error
            context.Response.Redirect("/Home/Error");
        }
    }
}
