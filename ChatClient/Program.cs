using Anthropic;
using Anthropic.Core;
using ChatClient;
using Microsoft.Extensions.AI;
using OpenAI;

Console.WriteLine("Hello, World! Let's ask AI some questions!");

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var appOptions = new AppOptions();
configuration.Bind(appOptions);

IAiService aiService = null!;
IChatClient chatClient = null!;
AiOptions aiOptions;

var message = "Would you like to use (A)nthropic HTTP or (O)penAI HTTP or (M)icrosoft OpenAI SDK or Anthropi(c) SDK?";
Console.WriteLine(message);

var userInput = Console.ReadLine()?.ToUpper();
while (userInput != null && userInput != "A" && userInput != "O" && userInput != "M" && userInput != "C")
{
    Console.WriteLine(message);
    userInput = Console.ReadLine()?.ToUpper();
}

switch (userInput)
{
    case "A":
        aiOptions = appOptions.AiOptions.Single(x => x.Provider == "Anthropic");
        aiService = new AnthropicAiService(aiOptions);

        break;
    case "O":
        aiOptions = appOptions.AiOptions.Single(x => x.Provider == "OpenAI");
        aiService = new OpenAiService(aiOptions);
        break;

    case "M":
        aiOptions = appOptions.AiOptions.Single(x => x.Provider == "OpenAI");
        chatClient = new OpenAIClient(aiOptions.ApiKey).GetChatClient(aiOptions.Model).AsIChatClient();
        break;

    case "C":
        aiOptions = appOptions.AiOptions.Single(x => x.Provider == "Anthropic");
        chatClient =
            new AnthropicClient(new ClientOptions { APIKey = aiOptions.ApiKey }).AsIChatClient(aiOptions.Model);
        break;
}


var cts = new CancellationTokenSource();

var thinkingTask = Task.Run(async () =>
{
    while (!cts.Token.IsCancellationRequested)
    {
        Console.Write(".");
        await Task.Delay(500);
    }
});

var userPrompt = "Who was the predominant founder of Microsoft?";

string response;
if (userInput == "M" || userInput == "C")
{
    var chatResponse = await chatClient.GetResponseAsync(userPrompt);
    response = chatResponse.Text;
}
else
{
    response = await aiService.AskAi(userPrompt);
}

cts.Cancel();
await thinkingTask;
Console.WriteLine();

Console.WriteLine(response);