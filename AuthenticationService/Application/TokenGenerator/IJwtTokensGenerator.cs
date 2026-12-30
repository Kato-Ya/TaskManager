using AuthenticationService.Dto;
using AuthenticationService.Models;

namespace AuthenticationService.TokenGenerator;
public interface IJwtTokensGenerator
{
    Task<(string accessToken, RefreshToken refreshToken)> GenerateTokensAsync(UserDto userInfo);
    Task<(string accessToken, RefreshToken refreshToken)?> TryRotateTokensAsync(string currentId, UserDto userInfo);
    Task<RefreshToken?> ValidateRefreshTokenAsync(string refreshTokenId);
    Task<bool> InvalidateRefreshTokenAsync(string refreshTokenId);
}