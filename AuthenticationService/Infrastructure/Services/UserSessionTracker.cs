using AuthenticationService.GrpcServices;
using AuthenticationService.Interfaces;
using Microsoft.Extensions.Logging;

namespace AuthenticationService.Services;
public class UserSessionTracker : IUserSessionTracker
{
    private readonly GrpcUserSessionClientService _grpcUserSessionClient;
    private readonly ILogger<UserSessionTracker> _logger;

    public UserSessionTracker(
        GrpcUserSessionClientService grpcUserSessionClient,
        ILogger<UserSessionTracker> logger)
    {
        _grpcUserSessionClient  = grpcUserSessionClient;
        _logger = logger;
    }

    public async Task TrackUserSignInAsync(int userId, string ip, string userAgent)
    {
        try
        {
            await _grpcUserSessionClient.SignInUserSessionAsync(userId, ip, userAgent);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Session sign-in tracking failed for user {UserId}", userId);
        }
    }

    public async Task TrackUserSignOutAsync(int userId)
    {
        try
        {
            await _grpcUserSessionClient.SignOutUserSessionAsync(userId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Session sign-out tracking failed for user {UserId}", userId);
        }
    }
}
