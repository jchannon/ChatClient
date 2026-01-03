public class AppOptions
{
    public AiOptions[] AiOptions { get; set; }
}

public class AiOptions
{
    public string Provider { get; set; } = "Anthropic";


    public string ApiKey { get; set; } = string.Empty;


    public string ApiEndpoint { get; set; } = "https://api.anthropic.com/v1/messages";


    public string Model { get; set; } = "claude-sonnet-4-5-20250929";


    public int MaxTokens { get; set; } = 2000;
}