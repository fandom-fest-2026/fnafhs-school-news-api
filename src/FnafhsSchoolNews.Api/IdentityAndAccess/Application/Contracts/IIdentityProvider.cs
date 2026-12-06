namespace FnafhsSchoolNews.Api.IdentityAndAccess.Application.Contracts;

public interface IIdentityProvider
{
    Task<SessionTokens> SignInAsync(string email, string password, CancellationToken cancellationToken);
    Task<SessionTokens> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
    Task SignOutAsync(string accessToken, CancellationToken cancellationToken);
}
