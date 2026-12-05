namespace FnafhsSchoolNews.Application.IdentityAndAccess;

public sealed record Actor(Guid UserId, bool CanReview, string? Email = null);

public sealed record SessionTokens(string AccessToken, string RefreshToken, int ExpiresIn, string TokenType);

public interface IIdentityProvider
{
    Task<SessionTokens> SignInAsync(string email, string password, CancellationToken cancellationToken);
    Task<SessionTokens> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
    Task SignOutAsync(string accessToken, CancellationToken cancellationToken);
}
