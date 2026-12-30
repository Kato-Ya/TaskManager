using UserService.Services;
using UserService.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Ardalis.Specification.EntityFrameworkCore;
using Ardalis.Specification;
using UserService.PasswordWorker;
using UserService.Repositories;
using UserService.GrpcServices;

namespace UserService;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUserServices(this IServiceCollection services)
    {
        //TODO: Verification comment
        services.AddScoped<IUserService, Services.UserService>();
        services.AddScoped<IUserLookupService, UserLookupService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserRoleService, UserRoleService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IUserSessionService, UserSessionService>();

        services.AddScoped(typeof(IRepositoryBase<>), typeof(EfRepositoryUser<>));

        //gRPC
        services.AddScoped<GrpcUserServerService>();
        services.AddScoped<GrpcUserSessionServerService>();

        return services;
    }
}
