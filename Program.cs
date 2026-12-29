using System.Text;
using Microsoft.Extensions.AI;
using TicketClassifier.Evaluation;
using TicketClassifier.Services;

Console.OutputEncoding = Encoding.UTF8;
var mode = args.FirstOrDefault()?.ToLowerInvariant();
if (mode is "--help" or "-h")
{
    Console.WriteLine("""
        dotnet run -- --classify "نص التذكرة"
        dotnet run -- --eval
        dotnet run -- --rag "سؤال عن الخدمة"
        dotnet run -- --approve "اقفل التذكرة 5002"
        dotnet run -- --demo
        """);
    return;
}
if (mode == "--demo")
{
    SimilarityDemo.Run();
    return;
}
if (mode is not (null or "--classify" or "--eval" or "--rag" or "--approve"))
{
    Console.WriteLine("Unknown command. Run with --help.");
    return;
}
var input = string.Join(" ", args.Skip(1));
if (mode is "--classify" or "--rag" or "--approve" && string.IsNullOrWhiteSpace(input))
{
    Console.WriteLine("Add a message after the command. Run with --help.");
    return;
}
try
{
    using var chat = OpenAIChatClientFactory.CreateFromEnvironment();
    if (chat is null)
    {
        Console.WriteLine("Set OPENAI_API_KEY, or AI_PROVIDER=Gemini and GEMINI_API_KEY.");
        return;
    }
    switch (mode)
    {
        case "--classify":
            var result = await new TicketClassifierService(chat).ClassifyAsync(input, CancellationToken.None);
            Console.WriteLine($"Category: {result.Category}\nPriority: {result.Priority}\nSummary: {result.Summary}\nConfidence: {result.Confidence:F2}");
            break;
        case "--rag":
            using (var embeddings = OpenAIChatClientFactory.CreateFromEmbeddings())
                await new RagAssistant(chat, embeddings).AskAsync(input);
            break;
        case "--approve":
            using (var invokingChat = new FunctionInvokingChatClient(chat))
                await new ApprovalAssistant(invokingChat).AskAsync(input);
            break;
        default:
            await EvalRunner.RunAsync(new TicketClassifierService(chat));
            break;
    }
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Review required: {ex.Message}");
}
