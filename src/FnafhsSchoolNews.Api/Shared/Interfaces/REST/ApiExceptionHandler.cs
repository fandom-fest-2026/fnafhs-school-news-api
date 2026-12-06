using FnafhsSchoolNews.Api.Shared.Application.Exceptions;
using FnafhsSchoolNews.Api.Shared.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FnafhsSchoolNews.Api.Shared.Interfaces.REST;

public sealed class ApiExceptionHandler(IProblemDetailsService problems, ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            DomainException => (400, exception.Message),
            NotFoundException => (404, "No se encontró el recurso solicitado."),
            ForbiddenException => (403, "No tienes permiso para realizar esta acción."),
            ConflictException => (409, exception.Message),
            InvalidCredentialsException => (401, "No se pudo validar el acceso. Revisa tus credenciales o sesión."),
            DependencyUnavailableException => (503, exception.Message),
            IdentityProviderException or HttpRequestException or TaskCanceledException => (502, "El servicio de acceso no está disponible. Inténtalo más tarde."),
            _ => (500, "No se pudo completar la operación.")
        };
        // Deliberately omit exception messages, request bodies and tokens from logs.
        if (status >= 500) logger.LogError("Request failed: {ExceptionType}; trace {TraceId}", exception.GetType().Name, context.TraceIdentifier);
        context.Response.StatusCode = status;
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails { Status = status, Title = title, Extensions = { ["traceId"] = context.TraceIdentifier } }
        });
    }
}
