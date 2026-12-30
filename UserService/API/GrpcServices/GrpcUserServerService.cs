using Grpc.Core;
using Microsoft.AspNetCore.Authorization;
using UserService.Entities;
using UserService.Interfaces;
using UserService.Protos;

namespace UserService.GrpcServices;

public class GrpcUserServerService : UserGrpc.UserGrpcBase
{
    private readonly IUserLookupService _userLookupService;

    public GrpcUserServerService(IUserLookupService userLookupService)
    {
        _userLookupService = userLookupService;
    }

    [Authorize(Policy = "GrpcUserLookup")]
    public override async Task<UserResponse> GetUserById(UserIdRequest request, ServerCallContext context)
    {
        var user = await _userLookupService.GetUserByIdAsync(request.Id, context.CancellationToken);

        if (user == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"User with id {request.Id} not found"));
        }

        return ToUserResponse(user);
    }

    [Authorize(Policy = "GrpcAuthService")]
    public override async Task<UserResponse> GetUserByName(UserNameRequest request, ServerCallContext context)
    {
        var user = await _userLookupService.GetUserByNameAsync(request.Username, context.CancellationToken);

        if (user == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"User with name {request.Username} not found"));
        }

        return ToUserResponse(user);
    }

    [Authorize(Policy = "GrpcAuthService")]
    public override async Task<VerifyCredentialsResponse> VerifyCredentials(
        VerifyCredentialsRequest request, ServerCallContext context)
    {
        var user = await _userLookupService.VerifyCredentialsAsync(
            request.Username, request.Password, context.CancellationToken);

        if (user == null)
        {
            return new VerifyCredentialsResponse { Success = false };
        }

        return new VerifyCredentialsResponse
        {
            Success = true,
            User = ToUserResponse(user)
        };
    }

    private static UserResponse ToUserResponse(Users user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        CreatedAt = user.CreatedAt.ToString("O"),
        Roles = { user.UserRoles.Where(ur => ur.Role != null).Select(ur => ur.Role.Name) }
    };
}
