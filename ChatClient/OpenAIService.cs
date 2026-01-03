using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatClient;

public class OpenAiService(AiOptions options) : IAiService
{
    public async Task<string> AskAi(string userPrompt)
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);

        var requestBody = new
        {
            model = options.Model,
            input = new[]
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


        var result = JsonSerializer.Deserialize<OpenAiResponse>(responseBody);

        if (result?.Outputs == null || result.Outputs.Length == 0)
        {
            throw new InvalidOperationException("Empty response from LLM");
        }

        if (result.Outputs.Length == 1)
        {
            return result.Outputs[0].Contents![0].Text;
        }

        return result.Outputs[1].Contents![0].Text;
    }

    private record OpenAiResponse([property: JsonPropertyName("output")] Output[] Outputs);

    private record Output(
        [property: JsonPropertyName("content")]
        Content[]? Contents);

    private record Content([property: JsonPropertyName("text")] string Text);
}