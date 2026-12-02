using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Authentication.Certificate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Common.Auth;

public static class GrpcTlsExtensions
{
    private const string ServiceNameClaim = "grpc_service";
    private const string ClientCertificateKey = "GrpcClientCertificate";

    public static IServiceCollection AddGrpcCertificateAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication().AddCertificate(options =>
        {
            options.AllowedCertificateTypes = CertificateTypes.Chained;
            options.ChainTrustValidationMode = X509ChainTrustMode.CustomRootTrust;
            options.RevocationMode = X509RevocationMode.NoCheck;

            var caPath = configuration["GrpcTls:CaCertificatePath"];
            if (!string.IsNullOrWhiteSpace(caPath))
            {
                options.CustomTrustStore.Add(X509Certificate2.CreateFromPem(File.ReadAllText(caPath)));
            }

            options.Events = new CertificateAuthenticationEvents
            {
                OnCertificateValidated = context =>
                {
                    var serviceNames = context.ClientCertificate.Extensions
                        .OfType<X509SubjectAlternativeNameExtension>()
                        .SelectMany(extension => extension.EnumerateDnsNames())
                        .Take(2)
                        .ToArray();

                    if (serviceNames.Length != 1)
                    {
                        context.Fail("A service certificate must declare one DNS name.");
                        return Task.CompletedTask;
                    }

                    var identity = new ClaimsIdentity(
                        [new Claim(ServiceNameClaim, serviceNames[0])], context.Scheme.Name);
                    context.Principal = new ClaimsPrincipal(identity);
                    context.Success();
                    return Task.CompletedTask;
                }
            };
        });

        return services;
    }

    public static void AddGrpcServicePolicy(this AuthorizationOptions options, string policyName, params string[] serviceNames)
    {
        options.AddPolicy(policyName, policy => policy
            .AddAuthenticationSchemes(CertificateAuthenticationDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser()
            .RequireClaim(ServiceNameClaim, serviceNames));
    }

    public static IHttpClientBuilder AddServiceGrpcClient<TClient>(
        this IServiceCollection services, IConfiguration configuration, string addressKey) where TClient : class
    {
        services.TryAddKeyedSingleton<X509Certificate2>(ClientCertificateKey, (_, _) =>
        {
            var certificatePath = configuration["GrpcTls:ClientCertificatePath"]
                ?? throw new InvalidOperationException("GrpcTls:ClientCertificatePath is not configured.");
            var keyPath = configuration["GrpcTls:ClientKeyPath"]
                ?? throw new InvalidOperationException("GrpcTls:ClientKeyPath is not configured.");

            return X509Certificate2.CreateFromPemFile(certificatePath, keyPath);
        });

        return services.AddGrpcClient<TClient>(options =>
        {
            if (!Uri.TryCreate(configuration[addressKey], UriKind.Absolute, out var address) ||
                address.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException($"{addressKey} must be an HTTPS address.");
            }

            options.Address = address;
        }).ConfigurePrimaryHttpMessageHandler(provider => new HttpClientHandler
        {
            AllowAutoRedirect = false,
            ClientCertificates = { provider.GetRequiredKeyedService<X509Certificate2>(ClientCertificateKey) }
        });
    }
}
