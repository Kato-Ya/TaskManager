using AuthenticationService.Dto;
using AuthenticationService.Exceptions;
using AuthenticationService.Interfaces;
using AuthenticationService.TokenGenerator;

namespace AuthenticationService.Services;
public class AuthService : IAuthService
{
    private readonly IJwtTokensGenerator _jwtTokenGenerator;
    private readonly IUserClientService _userClient;
    private readonly IUserSessionTracker _userSessionTracker;

    public AuthService(
        IJwtTokensGenerator jwtTokenGenerator,
        IUserClientService userClient,
        IUserSessionTracker userSessionTracker)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
        _userClient = userClient;
        _userSessionTracker = userSessionTracker;
    }

    public async Task<AuthHttpResponse?> SignIn(SignInDto request, string ip, string userAgent)
    {
        var user = await _userClient.VerifyCredentialsAsync(request.Username, request.Password);

        if (user == null)
        {
            return null;
        }

        var (accessToken, refreshToken) = await _jwtTokenGenerator.GenerateTokensAsync(user);
        await _userSessionTracker.TrackUserSignInAsync(user.Id, ip, userAgent);

        return new AuthHttpResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Id,
            ExpiresIn = refreshToken.ExpiresIn
        };
    }

    public async Task<AuthHttpResponse?> Refresh(string refreshTokenId)
    {
        var refreshToken = await _jwtTokenGenerator.ValidateRefreshTokenAsync(refreshTokenId);
        if (refreshToken == null)
        {
            return null;
        }

        var userInfo = await _userClient.GetUserByIdAsync(refreshToken.UserId);
        if (userInfo == null)
        {
            throw new UserNotFoundException("User not found");
        }

        var rotatedTokens = await _jwtTokenGenerator.TryRotateTokensAsync(refreshToken.Id, userInfo);
        if (rotatedTokens == null)
        {
            return null;
        }

        var (accessToken, newRefreshToken) = rotatedTokens.Value;
        return new AuthHttpResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken.Id,
            ExpiresIn = newRefreshToken.ExpiresIn
        };
    }

    public async Task SignOut(string refreshTokenId)
    {
        var refreshToken = await _jwtTokenGenerator.ValidateRefreshTokenAsync(refreshTokenId);
        if (refreshToken != null && await _jwtTokenGenerator.InvalidateRefreshTokenAsync(refreshToken.Id))
        {
            await _userSessionTracker.TrackUserSignOutAsync(refreshToken.UserId);
        }
    }

}
