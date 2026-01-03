namespace ChatClient;

public interface IAiService
{
    Task<string> AskAi(string userPrompt);
}