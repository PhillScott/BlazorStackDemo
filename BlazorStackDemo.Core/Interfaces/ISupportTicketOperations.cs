using BlazorStackDemo.Core.Entities;

namespace BlazorStackDemo.Core.Interfaces;

public interface ISupportTicketOperations
{
    Task<IReadOnlyList<SupportTicket>> SearchAsync(string? searchTerm, CancellationToken cancellationToken = default);
    Task<SupportTicket?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TicketNote> AddNoteAsync(
        int supportTicketId,
        string content,
        string addedBy,
        CancellationToken cancellationToken = default);
}
