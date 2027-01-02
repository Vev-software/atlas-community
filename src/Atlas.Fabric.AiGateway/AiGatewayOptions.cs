namespace Vev.Atlas.Fabric.AiGateway;

/// <summary>
/// Configuration for an OpenAI-compatible AI gateway, such as agentgateway. Read from the
/// "Atlas:AiGateway" config section. The gateway holds the model provider credentials; Atlas only
/// holds the key the gateway issued to it, if the gateway requires one.
/// </summary>
public sealed class AiGatewayOptions
{
    /// <summary>The configuration section name: "Atlas:AiGateway".</summary>
    public const string SectionName = "Atlas:AiGateway";

    /// <summary>Base URL of the gateway, with or without a trailing <c>/v1</c>.</summary>
    public string? BaseUrl { get; set; }

    /// <summary>Model name as the gateway knows it. Required.</summary>
    public string? Model { get; set; }

    /// <summary>Key sent as a bearer token. Leave empty for a gateway that does not require one.</summary>
    public string? ApiKey { get; set; }

    /// <summary>Maximum tokens for the completion response. Defaults to 1024.</summary>
    public int MaxTokens { get; set; } = 1024;
}
