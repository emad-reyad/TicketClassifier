using Microsoft.Extensions.AI;
using System.Text;
using TicketClassifier.Evaluation;
using TicketClassifier.Services;

Console.OutputEncoding = Encoding.UTF8;

var chatClient = OpenAIChatClientFactory.CreateFromEnvironment();
var embeddings = OpenAIChatClientFactory.CreateFromEmbeddings();
if (chatClient is null)
{
    Console.WriteLine("Set an API key for the selected provider:");
    Console.WriteLine("  OpenAI: set OPENAI_API_KEY (optionally set OPENAI_MODEL).");
    Console.WriteLine("  Gemini: set AI_PROVIDER=Gemini and GEMINI_API_KEY (optionally set GEMINI_MODEL).");
    return;
}



var rag = new RagAssistant(chatClient, embeddings);
await rag.AskAsync("‰”Ì  «·»«”Ê—œ » «⁄Ì° √⁄„· ≈ÌÂø");

 

//var assistance = new ApprovalAssistant(chatClient);
//await assistance.AskAsync("«ﬁ›· «· –ﬂ—… —ﬁ„ 5002 ·Ê ”„Õ ");

//var classifier = new TicketClassifierService(chatClient);

//if (args.Length > 0)
//{
//    var ticket = string.Join(' ', args);
//    try
//    {
//        var result = await classifier.ClassifyAsync(ticket, CancellationToken.None);
//        Console.WriteLine($"Category:   {result.Category}");
//        Console.WriteLine($"Priority:   {result.Priority}");
//        Console.WriteLine($"Summary:    {result.Summary}");
//        Console.WriteLine($"Confidence: {result.Confidence:F2}");
//    }
//    catch (InvalidOperationException ex)
//    {
//        Console.WriteLine($"ESCALATED ·≈‰”«‰: {ex.Message}");
//    }
//}
//else
//{
//    await EvalRunner.RunAsync(classifier);
//}
