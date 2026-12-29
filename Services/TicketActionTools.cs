using System.ComponentModel;

// أداة كتابة: دي بتغيّر بيانات، فمش هتشتغل لوحدها أبدًا.
// هنلفّها بـ ApprovalRequiredAIFunction في المساعد،
// فالنموذج يقترح والإنسان يوافق أو يرفض قبل التنفيذ.
public sealed class TicketActionTools
{
    private static readonly HashSet<int> OpenTickets = [5001, 5002, 5003];

    [Description("Closes a support ticket by its ticket id. This changes data.")]
    public string CloseTicket(
        [Description("The numeric ticket id")] int ticketId)
    {
        Console.WriteLine($"  [Tool executed] CloseTicket({ticketId})");
        return OpenTickets.Remove(ticketId)
            ? $"Ticket {ticketId} closed."
            : $"Ticket {ticketId} was not open.";
    }
}
