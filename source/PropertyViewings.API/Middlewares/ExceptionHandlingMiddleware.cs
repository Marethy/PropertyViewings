using PropertyViewings.Application.Exceptions;
using PropertyViewings.Application.Response;

namespace PropertyViewings.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var response = ex switch
        {
            BadRequestException e => ApiResponse.ErrorResponse(e.Message, 400),
            NotFoundException e   => ApiResponse.ErrorResponse(e.Message, 404),
            ConflictException e   => ApiResponse.ErrorResponse(e.Message, 409),
            _                     => ApiResponse.ErrorResponse("An unexpected error occurred.", 500)
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsJsonAsync(response);
    }
}
