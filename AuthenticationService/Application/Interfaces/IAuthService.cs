using AuthenticationService.Dto;

namespace AuthenticationService.Interfaces;
public interface IAuthService
{
    Task<AuthHttpResponse?> SignIn(SignInDto request, string ip, string userAgent);
    Task<AuthHttpResponse?> Refresh(string refreshTokenId);
    Task SignOut(string refreshTokenId);
}