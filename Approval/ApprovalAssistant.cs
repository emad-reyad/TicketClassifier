using Microsoft.Extensions.AI;
using System.Data;

// المساعد مع موافقة إنسان:
// 1) النموذج يطلب أداة الكتابة
// 2) البرنامج يوقف ويعرض الطلب عليك في الكونسول
// 3) تكتب y للموافقة أو n للرفض
// 4) القرار يرجع للنموذج، والأداة تتنفذ بس لو وافقت
public sealed class ApprovalAssistant(IChatClient chat)
{
    private readonly TicketActionTools _tools = new();

    public async Task AskAsync(string question)
    {
        var options = new ChatOptions
        {
            Temperature = 0.1f,
            Tools =
            [
                // اللفّة دي هي كل الفكرة: الأداة دي محتاجة موافقة قبل ما تشتغل
                new ApprovalRequiredAIFunction(
                    AIFunctionFactory.Create(_tools.CloseTicket))                    
            ]
        };

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System,
                "You are a support assistant. Use the provided tool when the " +
                "user asks to close a ticket. Answer in the user's language."),
            new(ChatRole.User, question)
        };

         var response = await chat.GetResponseAsync(messages, options);
        messages.AddMessages(response);

        // لو في طلبات موافقة، اعرضها وخد قرار الإنسان
        var requests = response.Messages
            .SelectMany(m => m.Contents)
            .OfType<ToolApprovalRequestContent>()
            .ToList();

        while (requests.Count > 0)
        {
            var answers = new List<AIContent>();
            foreach (var request in requests)
            {
                var call = (FunctionCallContent)request.ToolCall;
                var args = call.Arguments is null
                    ? ""
                    : string.Join(", ", call.Arguments.Select(a => $"{a.Key}={a.Value}"));

                Console.WriteLine($"النموذج عايز يشغّل: {call.Name}({args})");
                Console.Write("توافق؟ اكتب y للموافقة أو n للرفض: ");
                var approved = Console.ReadLine()?.Trim().ToLowerInvariant() == "y";

                answers.Add(request.CreateResponse(
                    approved,
                    approved ? null : "The human declined. The ticket was NOT closed."));
            }

            messages.Add(new ChatMessage(ChatRole.User, answers));
            response = await chat.GetResponseAsync(messages, options);
            messages.AddMessages(response);

            requests = response.Messages
                .SelectMany(m => m.Contents)
                .OfType<ToolApprovalRequestContent>()
                .ToList();
        }

        Console.WriteLine(response.Text);
    }
}
