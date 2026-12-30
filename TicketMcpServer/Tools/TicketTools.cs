using ModelContextProtocol.Server;
using System.ComponentModel;

namespace TicketMcpServer.Tools;

// أدوات التذاكر المعروضة على MCP Server.
//
// القاعدة: اللي يتعرض هنا قراءة بس (Read-only).
// أداة الكتابة CloseTicket مش موجودة هنا عن قصد، لأنها
// بتغيّر بيانات ولازم تفضل ورا موافقة إنسان زي ما عملنا
// في ApprovalAssistant جوه المشروع الرئيسي.
[McpServerToolType]
public static class TicketTools
{
    // نفس التذاكر المفتوحة اللي في TicketActionTools بالمشروع الرئيسي.
    // في الشغل الحقيقي دي هتيجي من قاعدة البيانات.
    private static readonly HashSet<int> OpenTickets = [5001, 5002, 5003];

    [McpServerTool]
    [Description("Gets the status of a support ticket by its ticket id. Read-only: does not change any data.")]
    public static string GetTicketStatus(
        [Description("The numeric ticket id")] int ticketId)
    {
        return OpenTickets.Contains(ticketId)
            ? $"Ticket {ticketId} is open."
            : $"Ticket {ticketId} is not open (closed or does not exist).";
    }
}
