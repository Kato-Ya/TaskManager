using Authentication.Protos;
using AuthenticationService.Interfaces;
using AuthenticationService.TokenGenerator;
using Grpc.Core;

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

    public async Task<AuthResponse> SignIn(SignInRequest request, ServerCallContext context)
    {
        var user = await _userClient.VerifyCredentialsAsync(request.Username, request.Password);

        if (user == null)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid credentials"));
        }

        var (accessToken, refreshToken) = await _jwtTokenGenerator.GenerateTokensAsync(user);
        await _userSessionTracker.TrackUserSignInAsync(user.Id, context);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Id,
            ExpiresIn = refreshToken.ExpiresIn
        };
    }

    public async Task<AuthResponse> Refresh(RefreshRequest request, ServerCallContext context)
    {
        var refreshToken = await _jwtTokenGenerator.ValidateRefreshTokenAsync(request.RefreshToken);
        if (refreshToken == null)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid refresh token"));
        }

        var userInfo = await _userClient.GetUserByIdAsync(refreshToken.UserId);
        if (userInfo == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "User not found"));
        }

        var rotatedTokens = await _jwtTokenGenerator.TryRotateTokensAsync(refreshToken.Id, userInfo);
        if (rotatedTokens == null)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid refresh token"));
        }

        var (accessToken, newRefreshToken) = rotatedTokens.Value;
        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken.Id,
            ExpiresIn = newRefreshToken.ExpiresIn
        };
    }

    public async Task<SignOutResponse> SignOut(SignOutRequest request, ServerCallContext context)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (string.IsNullOrEmpty(request.RefreshToken))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "RefreshToken is null or empty"));
        }

        var refreshToken = await _jwtTokenGenerator.ValidateRefreshTokenAsync(request.RefreshToken);
        if (refreshToken != null && await _jwtTokenGenerator.InvalidateRefreshTokenAsync(refreshToken.Id))
        {
            await _userSessionTracker.TrackUserSignOutAsync(refreshToken.UserId);
        }

        return new SignOutResponse
        {
            Success = true
        };
    }

}
