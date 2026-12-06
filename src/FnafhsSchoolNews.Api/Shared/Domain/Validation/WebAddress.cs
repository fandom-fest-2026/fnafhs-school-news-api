using FnafhsSchoolNews.Api.Shared.Domain.Exceptions;

namespace FnafhsSchoolNews.Api.Shared.Domain.Validation;

public static class WebAddress
{
    public static string? Optional(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        value = value.Trim();
        if (value.Length > 1000 || !Uri.TryCreate(value, UriKind.Absolute, out var url) ||
            url.Scheme is not ("http" or "https") || !string.IsNullOrEmpty(url.UserInfo))
            throw new DomainException("El enlace debe ser una dirección HTTP o HTTPS válida.");
        return value;
    }
}
