using BistroCore.Api.Models;

namespace BistroCore.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateAccessToken(User user);
    (string Token, DateTime ExpiresAt) CreateRefreshToken();
}
