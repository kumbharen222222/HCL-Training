namespace Tickets.Api.Models;

public class TicketReply
{
    public int Id { get; set; }
    public int TicketId { get; set; }

    public string AuthorName { get; set; } = string.Empty;
    public string AuthorRole { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
