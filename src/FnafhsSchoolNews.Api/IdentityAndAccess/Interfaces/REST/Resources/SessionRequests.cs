using System.ComponentModel.DataAnnotations;

namespace FnafhsSchoolNews.Api.IdentityAndAccess.Interfaces.REST.Resources;

public sealed record SignInRequest([Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(1024)] string Password);
public sealed record RefreshRequest([Required, StringLength(8192)] string RefreshToken);
