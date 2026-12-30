using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AuthenticationService.Models;
using AuthenticationService.Repositories.TokenRepository;
using System.IdentityModel.Tokens.Jwt;
using AuthenticationService.Dto;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace AuthenticationService.TokenGenerator;

public class JwtTokensGenerator : IJwtTokensGenerator
{
    private readonly IConfiguration _config;
    private readonly IJwtRefreshTokenRepository _refreshTokenRepository;
    private readonly ILogger<JwtTokensGenerator> _logger;

    public JwtTokensGenerator(
        IConfiguration config,
        IJwtRefreshTokenRepository refreshTokenRepository,
        ILogger<JwtTokensGenerator> logger)
    {
        _config = config;
        _refreshTokenRepository = refreshTokenRepository;
        _logger = logger;
    }

    public async Task<(string accessToken, RefreshToken refreshToken)> GenerateTokensAsync(UserDto userInfo)
    {
        var tokens = GenerateTokens(userInfo);
        await _refreshTokenRepository.SaveAsync(tokens.refreshToken);
        return tokens;
    }

    public async Task<(string accessToken, RefreshToken refreshToken)?> TryRotateTokensAsync(
        string currentId, UserDto userInfo)
    {
        var tokens = GenerateTokens(userInfo);
        var rotated = await _refreshTokenRepository.TryRotateAsync(currentId, tokens.refreshToken);
        if (!rotated)
        {
            return null;
        }

        return tokens;
    }

    private (string accessToken, RefreshToken refreshToken) GenerateTokens(UserDto userInfo)
    {
        //Access Token
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var accessTokenExpires = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:AccessTokenLifetimeMinutes"]!));
        var claims = new List<Claim>
        {
            //new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            //new Claim(JwtRegisteredClaimNames.UniqueName, username),
            new Claim(JwtRegisteredClaimNames.Sub, userInfo.Id.ToString()),  
            new Claim(JwtRegisteredClaimNames.UniqueName, userInfo.Username),
            new Claim(JwtRegisteredClaimNames.Email, userInfo.Email),
        };
        //claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
        foreach (var role in userInfo.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: accessTokenExpires,
            signingCredentials: credentials
        );

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        //Refresh Token
        var refreshTokenId = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var refreshTokenExpires = DateTimeOffset.UtcNow.AddDays(int.Parse(_config["Jwt:RefreshTokenLifetimeDays"]!));

        var refreshToken = new RefreshToken(refreshTokenId)
        {
            UserId = userInfo.Id,
            ExpiresIn = refreshTokenExpires.ToUnixTimeSeconds()
        };

        return (accessToken, refreshToken);
    }

    public async Task<RefreshToken?> ValidateRefreshTokenAsync(string refreshTokenId)
    {
        return await _refreshTokenRepository.GetByIdAsync(refreshTokenId);
    }

    public async Task<bool> InvalidateRefreshTokenAsync(string refreshTokenId)
    {
        var invalidated = await _refreshTokenRepository.DeleteAsync(refreshTokenId);
        _logger.LogDebug("Refresh token invalidated: {Invalidated}", invalidated);
        return invalidated;
    }

}
