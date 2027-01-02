using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Vev.Atlas.Fabric;

namespace Vev.Atlas.Fabric.AiGateway;

/// <summary>
/// Gateway adapter for the Fabric AI contract. Calls the OpenAI-compatible chat completions
/// endpoint of a configurable gateway using raw HttpClient — no provider SDK.
/// </summary>
public sealed class AiGatewayProviderExtension(
    IOptions<AiGatewayOptions> options,
    IHttpClientFactory httpClientFactory) : IAiProviderExtension
{
    private const string Provider = "gateway";
    private const string Source = "ai:unconfigured";

    public string ProviderId => Provider;

    public AiAssistResult Assist(AiAssistRequest request)
    {
        var opts = options.Value;
        if (string.IsNullOrWhiteSpace(opts.BaseUrl) || string.IsNullOrWhiteSpace(opts.Model))
        {
            return AiAssistResult.Unavailable(Source);
        }

        using var message = new HttpRequestMessage(HttpMethod.Post, Endpoint(opts.BaseUrl))
        {
            Content = JsonContent.Create(new
            {
                model = opts.Model,
                max_completion_tokens = opts.MaxTokens,
                messages = new object[]
                {
                    new { role = "system", content = "Answer only from the grounded Atlas facts you are given. Be concise and say when the facts do not support the answer." },
                    new { role = "user", content = request.Grounding }
                }
            })
        };

        if (!string.IsNullOrWhiteSpace(opts.ApiKey))
        {
            message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opts.ApiKey);
        }

        using var client = httpClientFactory.CreateClient();
        using var response = client.Send(message);
        if (!response.IsSuccessStatusCode)
        {
            return AiAssistResult.Unavailable(Source);
        }

        var responseText = ReadAnswer(response.Content.ReadAsStream());
        return string.IsNullOrWhiteSpace(responseText)
            ? AiAssistResult.Unavailable(Source)
            : AiAssistResult.Available(responseText, "ai:" + Provider);
    }

    private static Uri Endpoint(string baseUrl)
    {
        var root = baseUrl.TrimEnd('/');
        if (root.EndsWith("/v1", StringComparison.OrdinalIgnoreCase))
        {
            root = root[..^3];
        }

        return new Uri(root + "/v1/chat/completions");
    }

    private static string? ReadAnswer(Stream body)
    {
        try
        {
            using var json = JsonDocument.Parse(body);
            return json.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or IndexOutOfRangeException)
        {
            return null;
        }
    }
}
