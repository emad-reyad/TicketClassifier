using System.ComponentModel;

namespace TicketClassifier.Models;

public sealed record TicketClassification(
    [property: Description("Best matching support category")] TicketCategory Category,
    [property: Description("Urgency based only on impact described in the ticket")] Priority Priority,
    [property: Description("One-sentence summary in the ticket's language")] string Summary,
    [property: Description("0 to 1 confidence; use below 0.6 when ambiguous")] double Confidence);
