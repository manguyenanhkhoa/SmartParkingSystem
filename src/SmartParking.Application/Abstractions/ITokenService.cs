using SmartParking.Domain;

namespace SmartParking.Application.Abstractions;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateAccessToken(AppUser user, IEnumerable<string> roles);
    string CreateRefreshToken();
}
