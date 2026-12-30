using AuthenticationService.Models;

namespace AuthenticationService.Repositories.TokenRepository;
public interface IJwtRefreshTokenRepository
{
    Task<RefreshToken?> GetByIdAsync(string id);
    Task SaveAsync(RefreshToken refreshToken);
    Task<bool> DeleteAsync(string id);
    Task<bool> TryRotateAsync(string currentId, RefreshToken replacement);
}