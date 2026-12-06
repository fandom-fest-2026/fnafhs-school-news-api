namespace FnafhsSchoolNews.Api.IdentityAndAccess.Application.Contracts;

public sealed record Actor(Guid UserId, bool CanReview, string? Email = null, bool CanManageCommunity = false);
