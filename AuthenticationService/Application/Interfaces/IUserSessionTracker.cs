namespace AuthenticationService.Interfaces;
public interface IUserSessionTracker
{
    Task TrackUserSignInAsync (int userId, string ip, string userAgent);
    Task TrackUserSignOutAsync (int userId);
}