using System.Security.Cryptography;
using System.Text;
using AuthenticationService.Data;
using AuthenticationService.Entities;
using AuthenticationService.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationService.Repositories.TokenRepository;
public class JwtRefreshTokenRepository : IJwtRefreshTokenRepository
{
    private readonly ApplicationDbContext _dbContext;

    public JwtRefreshTokenRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<RefreshToken?> GetByIdAsync(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }

        var tokenHash = HashToken(id);
        var record = await _dbContext.RefreshTokens.AsNoTracking().SingleOrDefaultAsync(token =>
            token.TokenHash == tokenHash && token.ExpiresAt > DateTimeOffset.UtcNow);

        if (record == null)
        {
            return null;
        }

        return new RefreshToken(id)
        {
            UserId = record.UserId,
            ExpiresIn = record.ExpiresAt.ToUnixTimeSeconds()
        };
    }

    public async Task SaveAsync(RefreshToken refreshToken)
    {
        _dbContext.RefreshTokens.Add(new RefreshTokenRecord
        {
            TokenHash = HashToken(refreshToken.Id),
            UserId = refreshToken.UserId,
            ExpiresAt = DateTimeOffset.FromUnixTimeSeconds(refreshToken.ExpiresIn)
        });
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var tokenHash = HashToken(id);
        var deleted = await _dbContext.RefreshTokens
            .Where(token => token.TokenHash == tokenHash)
            .ExecuteDeleteAsync();

        return deleted == 1;
    }

    public async Task<bool> TryRotateAsync(string currentId, RefreshToken replacement)
    {
        var currentHash = HashToken(currentId);
        var replacementHash = HashToken(replacement.Id);
        if (currentHash == replacementHash)
        {
            return false;
        }

        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(replacement.ExpiresIn);
        var updated = await _dbContext.RefreshTokens
            .Where(token => token.TokenHash == currentHash &&
                token.UserId == replacement.UserId &&
                token.ExpiresAt > DateTimeOffset.UtcNow)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(token => token.TokenHash, replacementHash)
                .SetProperty(token => token.ExpiresAt, expiresAt));

        return updated == 1;
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
