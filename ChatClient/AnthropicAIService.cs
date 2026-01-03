using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatClient;

public class AnthropicAiService(AiOptions options) : IAiService
{
    public async Task<string> AskAi(string userPrompt)
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);

        client.DefaultRequestHeaders.Add("x-api-key", options.ApiKey);
        client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

        var requestBody = new
        {
            model = options.Model,
            max_tokens = options.MaxTokens,
            messages = new[]
            {
                new { role = "user", content = userPrompt }
            }
        };

        var content = new StringContent(
            JsonSerializer.Serialize(requestBody),
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync(options.ApiEndpoint, content, CancellationToken.None);

        var responseBody = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(responseBody);
        }

        var result = JsonSerializer.Deserialize<AnthropicResponse>(responseBody);

        if (result?.Content == null || result.Content.Length == 0)
        {
            throw new InvalidOperationException("Empty response from LLM");
        }

        return result.Content[0].Text;
    }

    private record AnthropicResponse(
        [property: JsonPropertyName("content")]
        ContentBlock[] Content
    );

    private record ContentBlock(
        [property: JsonPropertyName("text")] string Text
    );
}