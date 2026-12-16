using AuthenticationService.Dto;
using AuthenticationService.Interfaces;
using AuthenticationService.Models;
using AuthenticationService.Repositories.TokenRepository;
using Grpc.Core;

namespace AuthenticationService.Tests;

internal class InMemoryRefreshTokenRepository : IJwtRefreshTokenRepository
{
    private readonly Dictionary<string, RefreshToken> _tokens = new();
    private readonly object _lock = new();

    public Task<RefreshToken?> GetByIdAsync(string id)
    {
        lock (_lock)
        {
            if (!_tokens.TryGetValue(id, out var token) || token.IsExpired)
            {
                return Task.FromResult<RefreshToken?>(null);
            }

            return Task.FromResult<RefreshToken?>(token);
        }
    }

    public Task SaveAsync(RefreshToken refreshToken)
    {
        lock (_lock)
        {
            _tokens.Add(refreshToken.Id, refreshToken);
        }

        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(string id)
    {
        lock (_lock)
        {
            return Task.FromResult(_tokens.Remove(id));
        }
    }

    public Task<bool> TryRotateAsync(string currentId, RefreshToken replacement)
    {
        lock (_lock)
        {
            if (!_tokens.TryGetValue(currentId, out var current) ||
                current.IsExpired || current.UserId != replacement.UserId || currentId == replacement.Id)
            {
                return Task.FromResult(false);
            }

            _tokens.Add(replacement.Id, replacement);
            _tokens.Remove(currentId);
            return Task.FromResult(true);
        }
    }

    public bool Contains(string id)
    {
        lock (_lock)
        {
            return _tokens.ContainsKey(id);
        }
    }
}

internal class FakeUserClientService : IUserClientService
{
    private readonly Dictionary<int, UserDto> _usersById = new();
    private readonly Dictionary<string, (UserDto User, string Password)> _usersByName =
        new(StringComparer.OrdinalIgnoreCase);

    public void Add(UserDto user, string password = "correct-password")
    {
        _usersById[user.Id] = user;
        _usersByName[user.Username] = (user, password);
    }

    public Task<UserDto?> GetUserByIdAsync(int userId)
    {
        _usersById.TryGetValue(userId, out var user);
        return Task.FromResult(user);
    }

    public Task<UserDto?> VerifyCredentialsAsync(string username, string password)
    {
        var valid = _usersByName.TryGetValue(username, out var entry) && entry.Password == password;
        return Task.FromResult(valid ? entry.User : null);
    }
}

internal class RecordingUserSessionTracker : IUserSessionTracker
{
    public List<int> SignedInUsers { get; } = new();
    public List<int> SignedOutUsers { get; } = new();

    public Task TrackUserSignInAsync(int userId, ServerCallContext context)
    {
        SignedInUsers.Add(userId);
        return Task.CompletedTask;
    }

    public Task TrackUserSignOutAsync(int userId)
    {
        SignedOutUsers.Add(userId);
        return Task.CompletedTask;
    }
}
