namespace BlazorStackDemo.Core.Entities;

public sealed class TicketNote
{
    public int Id { get; set; }
    public int SupportTicketId { get; set; }
    public SupportTicket? SupportTicket { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public required string AddedBy { get; set; }
}
