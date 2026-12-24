using System.Net;
using Application.Responses;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Middlewares;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger = logger;

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Unhandled exception");

        var response = exception is DbUpdateException
            ? new ApiResponse<string>(HttpStatusCode.Conflict,
                "Нельзя сохранить: такая запись уже есть, она используется или связанной записи не существует.")
            : new ApiResponse<string>(HttpStatusCode.InternalServerError, "Внутренняя ошибка сервера.");

        httpContext.Response.StatusCode = (int)response.StatusCode;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
        return true;
    }
}
