using BookStore.API.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IProblemDetailsService problemDetailsService,
        IHostEnvironment environment)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // العميل قفل الاتصال قبل الرد: مش خطأ، ومفيش حد هيقرأ الـ response
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            httpContext.Response.StatusCode = 499;
            return true;
        }

        var (status, title, detail) = Map(exception);

        if (status >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception on {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning("{Title}: {Message} ({Method} {Path})",
                title, exception.Message, httpContext.Request.Method, httpContext.Request.Path);
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        // تفاصيل الخطأ الداخلية بتظهر في الـ Development بس، ومش بتتسرب في الـ Production
        if (_environment.IsDevelopment() && status >= StatusCodes.Status500InternalServerError)
            problem.Extensions["exception"] = exception.ToString();

        httpContext.Response.StatusCode = status;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }

    private static (int Status, string Title, string Detail) Map(Exception exception) => exception switch
    {
        AppException app => (app.StatusCode, app.Title, app.Message),

        // لازم قبل DbUpdateException لأنه بيرث منه
        DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Conflict",
            "The record was modified by someone else. Please reload and try again."),

        DbUpdateException => (StatusCodes.Status409Conflict, "Conflict",
            "The operation conflicts with existing data."),

        UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized",
            "Authentication is required."),

        BadHttpRequestException bad => (bad.StatusCode, "Bad request", bad.Message),

        _ => (StatusCodes.Status500InternalServerError, "Server error", "An unexpected error occurred.")
    };
}
