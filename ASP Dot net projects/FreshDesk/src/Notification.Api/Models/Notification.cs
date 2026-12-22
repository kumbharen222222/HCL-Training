namespace Notifications.Api.Models;
public class Notification
{
public int Id { get; set; }
public string Event { get; set; } =
""; // TicketCreated, TicketReplied, TicketStatusChanged
public int TicketId { get; set; }
public int ContactId { get; set; } // who gets it. 0 = the support team (staff)
public string To { get; set; } =
""; // name shown on the screen
public string Channel { get; set; } =
"Email"; // Email, or SMS for Urgent tickets
public string Subject { get; set; } =
"";
public string Message { get; set; } =
"";
public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}