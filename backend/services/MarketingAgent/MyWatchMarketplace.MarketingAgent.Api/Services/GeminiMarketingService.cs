using System.Net.Http.Json;
using System.Text.Json;

namespace MyWatchMarketplace.MarketingAgent.Api.Services;

public record GeneratedSocialPost(
    string Headline,
    string Caption,
    string Hashtags,
    string CallToAction,
    string ImageIdea
);

public class GeminiMarketingService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GeminiMarketingService> _logger;

    public GeminiMarketingService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<GeminiMarketingService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<(GeneratedSocialPost? Post, string? Error)> GenerateHmtContentAsync(
        MarketplaceWatchSummary? watch,
        List<MarketplaceWatchSummary> fallbackHmtStock,
        string platform,
        string contentType,
        string? customTopic,
        string? tone,
        CancellationToken ct = default)
    {
        var apiKey = _configuration["Gemini:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        }

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return (null, "Gemini API key is not configured. Set Gemini:ApiKey or GEMINI_API_KEY.");
        }

        var model = _configuration["Gemini:Model"];
        if (string.IsNullOrWhiteSpace(model))
        {
            model = Environment.GetEnvironmentVariable("GEMINI_MODEL") ?? "gemini-3.5-flash-lite";
        }

        var inventoryContext = watch is not null
            ? JsonSerializer.Serialize(new
            {
                watch.Id,
                watch.Brand,
                watch.Model,
                watch.ReferenceNumber,
                PriceInr = watch.Price,
                watch.Condition,
                watch.Movement,
                watch.Year,
                watch.CaseSize,
                watch.DialColor,
                watch.Status,
                watch.HasBox,
                watch.HasPapers,
                watch.Description,
                MarketplaceUrl = $"https://thcwatches.com/?watch={watch.Id}"
            })
            : JsonSerializer.Serialize(fallbackHmtStock.Select(w => new
            {
                w.Id,
                w.Brand,
                w.Model,
                PriceInr = w.Price,
                w.Condition,
                w.Movement,
                w.Status,
                MarketplaceUrl = $"https://thcwatches.com/?watch={w.Id}"
            }));

        var systemPrompt = """
            You are the THC (The Heritage Club) HMT Watch Marketing Specialist.
            Audience: HMT watch collectors, mechanical watch enthusiasts, and vintage buyers in India and globally.
            Strict accuracy rules:
            - Never invent prices, dial originality, servicing history, box/papers, or movement specs not present in the provided inventory JSON.
            - If promoting a specific watch, include its exact INR price (₹) and its thcwatches.com link.
            - Avoid spammy sales language; write with authentic Indian horology & collector respect.
            - For instagram/reel_script, start with a strong 3-second hook and short punchy lines.
            - For facebook_group/group_post, follow respectful collector group etiquette (clear specs, condition, price in INR, DM/link to thcwatches.com).
            """;

        var userPrompt = $"""
            Create a {platform} post in format '{contentType}'.
            Tone: {(string.IsNullOrWhiteSpace(tone) ? "Authentic collector & trustworthy heritage dealer" : tone)}.
            {(string.IsNullOrWhiteSpace(customTopic) ? "" : $"Focus topic: {customTopic}")}

            Verified THC Marketplace Inventory JSON:
            {inventoryContext}
            """;

        var payload = new
        {
            system_instruction = new
            {
                parts = new[] { new { text = systemPrompt } }
            },
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = userPrompt } }
                }
            },
            generationConfig = new
            {
                temperature = 0.7,
                responseMimeType = "application/json",
                responseSchema = new
                {
                    type = "OBJECT",
                    properties = new
                    {
                        headline = new { type = "STRING" },
                        caption = new { type = "STRING" },
                        hashtags = new { type = "STRING" },
                        callToAction = new { type = "STRING" },
                        imageIdea = new { type = "STRING" }
                    },
                    required = new[] { "headline", "caption", "hashtags", "callToAction", "imageIdea" }
                }
            }
        };

        var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={Uri.EscapeDataString(apiKey)}";

        try
        {
            using var response = await _httpClient.PostAsJsonAsync(endpoint, payload, ct);
            var rawJson = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Gemini API returned {StatusCode}: {Body}", (int)response.StatusCode, rawJson);
                var googleMsg = TryExtractGeminiErrorMessage(rawJson);
                return (null, $"Gemini API error ({(int)response.StatusCode}): {googleMsg ?? "Check API key and quota."}");
            }

            using var doc = JsonDocument.Parse(rawJson);
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            if (string.IsNullOrWhiteSpace(text))
            {
                return (null, "Gemini returned an empty response.");
            }

            var parsed = JsonSerializer.Deserialize<GeneratedSocialPost>(
                text,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return parsed is not null
                ? (parsed, null)
                : (null, "Failed to parse structured JSON from Gemini.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Gemini API");
            return (null, $"Gemini request failed: {ex.Message}");
        }
    }

    private static string? TryExtractGeminiErrorMessage(string rawJson)
    {
        try
        {
            using var doc = JsonDocument.Parse(rawJson);
            if (doc.RootElement.TryGetProperty("error", out var err) &&
                err.TryGetProperty("message", out var msg))
            {
                return msg.GetString();
            }
        }
        catch { }
        return null;
    }
}
