using Google.GenAI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel; 
using TicketClassifier.Configuration;

namespace TicketClassifier.Services;

public static class OpenAIChatClientFactory
{
    private const string ProviderEnvironmentVariable = "AI_PROVIDER";
    private const string OpenAiApiKeyEnvironmentVariable = "OPENAI_API_KEY";
    private const string OpenAiModelEnvironmentVariable = "OPENAI_MODEL";
    private const string GeminiApiKeyEnvironmentVariable = "GEMINI_API_KEY";
    private const string GeminiModelEnvironmentVariable = "GEMINI_MODEL";
    private const string DefaultOpenAiModel = "gpt-4o-mini";
    private const string DefaultGeminiModel = "gemini-2.5-flash"; 

    public static IChatClient? CreateFromEnvironment()
    {
        LoadEnvironmentFile();
        var provider = GetProvider();
        return provider switch
        {
            AiProvider.OpenAI => CreateOpenAiClient(),
            AiProvider.Gemini => CreateGeminiClient(),
            _ => throw new InvalidOperationException($"Unsupported AI provider: {provider}.")
        };
    }
    public static IEmbeddingGenerator<string, Embedding<float>> CreateFromEmbeddings()
    {
        var apiKey = Environment.GetEnvironmentVariable(GeminiApiKeyEnvironmentVariable);
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("RAG embeddings require GEMINI_API_KEY, even when chat uses OpenAI.");
        var googleClient = new Google.GenAI.Client(apiKey: apiKey);
        return googleClient.AsIEmbeddingGenerator("gemini-embedding-001");
    }

    private static void LoadEnvironmentFile()
    {
        foreach (var searchRoot in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var directory = new DirectoryInfo(searchRoot);
            while (directory is not null)
            {
                var envFilePath = Path.Combine(directory.FullName, ".env");
                if (File.Exists(envFilePath))
                {
                    DotNetEnv.Env.NoClobber().Load(envFilePath);
                    return;
                }

                directory = directory.Parent;
            }
        }
    }

    private static AiProvider GetProvider()
    {
        var providerName = Environment.GetEnvironmentVariable(ProviderEnvironmentVariable)
            ?? nameof(AiProvider.OpenAI);

        if (Enum.TryParse<AiProvider>(providerName, ignoreCase: true, out var provider)
            && Enum.IsDefined(provider))
        {
            return provider;
        }

        throw new InvalidOperationException(
            $"Invalid {ProviderEnvironmentVariable} value '{providerName}'. Supported values: {string.Join(", ", Enum.GetNames<AiProvider>())}.");
    }

    private static IChatClient? CreateOpenAiClient()
    {
        var apiKey = Environment.GetEnvironmentVariable(OpenAiApiKeyEnvironmentVariable);
        if (string.IsNullOrWhiteSpace(apiKey))
            return null;

        var model = Environment.GetEnvironmentVariable(OpenAiModelEnvironmentVariable) ?? DefaultOpenAiModel;
        return new OpenAIClient(apiKey)
            .GetChatClient(model)
            .AsIChatClient();
    }

    private static IChatClient? CreateGeminiClient()
    {
        var apiKey = Environment.GetEnvironmentVariable(GeminiApiKeyEnvironmentVariable);
        if (string.IsNullOrWhiteSpace(apiKey))
            return null;
        var model = Environment.GetEnvironmentVariable(GeminiModelEnvironmentVariable) ?? DefaultGeminiModel;
        return new Client(apiKey: apiKey).AsIChatClient(model);
    }
}
