using UserService.Entities;

namespace UserService.Interfaces;
public interface IUserLookupService
{
    Task<Users?> GetUserByIdAsync(int userId, CancellationToken cancellationToken);
    Task<Users?> GetUserByNameAsync(string username, CancellationToken cancellationToken);
    Task<Users?> VerifyCredentialsAsync(string username, string password, CancellationToken cancellationToken);
}
