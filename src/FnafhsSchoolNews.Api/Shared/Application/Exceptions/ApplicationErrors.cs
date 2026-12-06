namespace FnafhsSchoolNews.Api.Shared.Application.Exceptions;

public sealed class NotFoundException : Exception;
public sealed class ForbiddenException : Exception;
public sealed class ConflictException(string message) : Exception(message);
public sealed class DependencyUnavailableException(string message) : Exception(message);
public sealed class InvalidCredentialsException : Exception;
public sealed class IdentityProviderException : Exception;
