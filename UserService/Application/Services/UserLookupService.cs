using Ardalis.Specification;
using Microsoft.Extensions.Logging;
using UserService.Entities;
using UserService.Interfaces;
using UserService.PasswordWorker;
using UserService.Specifications.UserSpecifications;

namespace UserService.Services;

public class UserLookupService : IUserLookupService
{
    private const string DummyPasswordHash =
        "PBKDF2-SHA256$600000$NbAdTGmCnnNh2R1W/PklSA==$aIzvWjMAAJHONptGfqfH5BY6LLIvh435+Ufvwh3eiRI=";

    private readonly IRepositoryBase<Users> _usersRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<UserLookupService> _logger;

    public UserLookupService(
        IRepositoryBase<Users> repository,
        IPasswordHasher passwordHasher,
        ILogger<UserLookupService> logger)
    {
        _usersRepository = repository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<Users?> GetUserByIdAsync(int userId, CancellationToken cancellationToken)
    {
        return await _usersRepository.FirstOrDefaultAsync(
            new UserGetByIdSpecification(userId), cancellationToken);
    }

    public async Task<Users?> GetUserByNameAsync(string username, CancellationToken cancellationToken)
    {
        return await _usersRepository.FirstOrDefaultAsync(
            new UserGetByNameSpecification(username), cancellationToken);
    }

    public async Task<Users?> VerifyCredentialsAsync(string username, string password, CancellationToken cancellationToken)
    {
        var user = await GetUserByNameAsync(username, cancellationToken);

        if (user == null)
        {
            _passwordHasher.Verify(DummyPasswordHash, password);
            return null;
        }

        var result = _passwordHasher.Verify(user.PasswordHash, password);
        if (result == PasswordCheckResult.Failed)
        {
            return null;
        }

        if (result == PasswordCheckResult.SuccessRehashNeeded)
        {
            await UpgradePasswordHashAsync(user, password, cancellationToken);
        }

        return user;
    }

    private async Task UpgradePasswordHashAsync(Users user, string password, CancellationToken cancellationToken)
    {
        try
        {
            user.PasswordHash = _passwordHasher.Hash(password);
            await _usersRepository.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Password hash upgraded for user {UserId}", user.Id);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Password hash upgrade failed for user {UserId}", user.Id);
        }
    }
}
