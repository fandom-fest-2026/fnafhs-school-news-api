namespace FnafhsSchoolNews.Api.IdentityAndAccess.Application.Contracts;

public sealed record SessionTokens(string AccessToken, string RefreshToken, int ExpiresIn, string TokenType);
