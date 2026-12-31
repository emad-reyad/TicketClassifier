
using Google.GenAI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;
using TicketClassifier.Configuration;

namespace TicketClassifier.Services;

public static class OpenAIChatClientFactory
{
    private const string ProviderEnvironmentVariable = "AI_PROVIDER";
    private const string OllamaHostEnvironmentVariable = "OLLAMA_HOST";
    private const string OllamaModelEnvironmentVariable = "OLLAMA_MODEL";
    private const string OllamaEmbeddingModelEnvironmentVariable = "OLLAMA_EMBEDDING_MODEL";
    private const string OpenAiApiKeyEnvironmentVariable = "OPENAI_API_KEY";
    private const string OpenAiModelEnvironmentVariable = "OPENAI_MODEL";
    private const string GeminiApiKeyEnvironmentVariable = "GEMINI_API_KEY";
    private const string GeminiModelEnvironmentVariable = "GEMINI_MODEL";
    private const string DefaultOllamaHost = "http://localhost:11434";
    private const string DefaultOllamaModel = "qwen2.5:7b";
    private const string DefaultOllamaEmbeddingModel = "nomic-embed-text";
    private const string DefaultOpenAiModel = "gpt-4o-mini";
    private const string DefaultGeminiModel = "gemini-2.5-flash";

    public static IChatClient? CreateFromEnvironment()
    {
        LoadEnvironmentFile();
        var provider = GetProvider();
        return provider switch
        {
            AiProvider.Ollama => CreateOllamaClient(),
            AiProvider.OpenAI => CreateOpenAiClient(),
            AiProvider.Gemini => CreateGeminiClient(),
            _ => throw new InvalidOperationException($"Unsupported AI provider: {provider}.")
        };
    }

    public static IEmbeddingGenerator<string, Embedding<float>> CreateFromEmbeddings()
    {
        LoadEnvironmentFile();
        var provider = GetProvider();
        if (provider == AiProvider.Gemini)
        {
            var apiKey = Environment.GetEnvironmentVariable(GeminiApiKeyEnvironmentVariable);
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("RAG embeddings require GEMINI_API_KEY when AI_PROVIDER=Gemini.");
            var googleClient = new Google.GenAI.Client(apiKey: apiKey);
            return googleClient.AsIEmbeddingGenerator("gemini-embedding-001");
        }

        var host = Environment.GetEnvironmentVariable(OllamaHostEnvironmentVariable) ?? DefaultOllamaHost;
        var model = Environment.GetEnvironmentVariable(OllamaEmbeddingModelEnvironmentVariable) ?? DefaultOllamaEmbeddingModel;
        return new OllamaApiClient(new Uri(host), model);
    }

    private static IChatClient CreateOllamaClient()
    {
        var host = Environment.GetEnvironmentVariable(OllamaHostEnvironmentVariable) ?? DefaultOllamaHost;
        var model = Environment.GetEnvironmentVariable(OllamaModelEnvironmentVariable) ?? DefaultOllamaModel;
        return new OllamaApiClient(new Uri(host), model);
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
            ?? nameof(AiProvider.Ollama);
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
        return new OpenAIClient(apiKey).GetChatClient(model).AsIChatClient();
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
