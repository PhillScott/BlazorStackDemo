namespace BlazorStackDemo.Core.Entities;

public sealed class SupportTicket
{
    public int Id { get; set; }
    public required string Reference { get; set; }
    public required string CustomerName { get; set; }
    public required string Subject { get; set; }
    public required string Description { get; set; }
    public required string Status { get; set; }
    public TicketPriority Priority { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public required string AssignedTo { get; set; }
    public ICollection<TicketNote> Notes { get; set; } = new List<TicketNote>();
}

public enum TicketPriority
{
    Low,
    Normal,
    High
}
