using Authentication.Protos;
using AuthenticationService.Dto;
using AuthenticationService.Exceptions;
using AuthenticationService.Interfaces;
using Grpc.Core;

namespace AuthenticationService.GrpcServices;
public static class AuthServiceExtensions
{
    public static async Task<AuthResponse> SignIn(this IAuthService authService, SignInRequest request, ServerCallContext context)
    {
        var (ip, userAgent) = ExtractUserInfo(context);
        var response = await authService.SignIn(new SignInDto
        {
            Username = request.Username,
            Password = request.Password
        }, ip, userAgent);

        if (response == null)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid credentials"));
        }

        return ToAuthResponse(response);
    }

    public static async Task<AuthResponse> Refresh(this IAuthService authService, RefreshRequest request, ServerCallContext context)
    {
        try
        {
            var response = await authService.Refresh(request.RefreshToken);
            if (response == null)
            {
                throw new RpcException(new Status(StatusCode.Unauthenticated, "Invalid refresh token"));
            }

            return ToAuthResponse(response);
        }
        catch (UserNotFoundException ex)
        {
            throw new RpcException(new Status(StatusCode.NotFound, ex.Message));
        }
    }

    public static async Task<SignOutResponse> SignOut(this IAuthService authService, SignOutRequest request, ServerCallContext context)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (string.IsNullOrEmpty(request.RefreshToken))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "RefreshToken is null or empty"));
        }

        await authService.SignOut(request.RefreshToken);

        return new SignOutResponse
        {
            Success = true
        };
    }

    private static AuthResponse ToAuthResponse(AuthHttpResponse response) => new()
    {
        AccessToken = response.AccessToken,
        RefreshToken = response.RefreshToken,
        ExpiresIn = response.ExpiresIn
    };

    private static (string ip, string userAgent) ExtractUserInfo(ServerCallContext context)
    {
        if (context == null)
        {
            return ("0.0.0.0", "HTTP_CLIENT");
        }

        var ipHeader = context.RequestHeaders.FirstOrDefault(h => h.Key == "x-forwarded-for");
        var ip = ipHeader?.Value
             ?? context.Peer.Replace("ipv4:", "").Split(':').FirstOrDefault()
             ?? "";

        var userAgent = context.RequestHeaders.FirstOrDefault(h => h.Key == "user-agent")?.Value ?? "";

        return (ip, userAgent);
    }
}
