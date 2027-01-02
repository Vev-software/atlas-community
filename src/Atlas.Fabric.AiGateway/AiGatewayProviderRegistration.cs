using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vev.Atlas.Fabric;

namespace Vev.Atlas.Fabric.AiGateway;

/// <summary>
/// Extension methods to register the AI gateway provider. Call <c>AddAiGatewayProvider()</c> to
/// opt in. Without this call, the gateway provider is invisible to the runtime.
/// </summary>
public static class AiGatewayProviderRegistration
{
    /// <summary>
    /// Register the gateway provider. Reads configuration from the "Atlas:AiGateway" section. The
    /// provider becomes available for routing when a tenant's AI module is configured with
    /// provider = "gateway".
    /// </summary>
    public static IServiceCollection AddAiGatewayProvider(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AiGatewayOptions>(configuration.GetSection(AiGatewayOptions.SectionName));
        services.AddHttpClient<AiGatewayProviderExtension>();
        services.AddSingleton<IAiProviderExtension, AiGatewayProviderExtension>();
        return services;
    }
}
