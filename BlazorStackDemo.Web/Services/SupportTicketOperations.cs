using BlazorStackDemo.Core.Entities;
using BlazorStackDemo.Core.Interfaces;
using BlazorStackDemo.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorStackDemo.Web.Services;

public sealed class SupportTicketOperations(ApplicationDbContext dbContext) : ISupportTicketOperations
{
    public async Task<IReadOnlyList<SupportTicket>> SearchAsync(
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var tickets = dbContext.SupportTickets.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim()
                .Replace("\\", "\\\\", StringComparison.Ordinal)
                .Replace("%", "\\%", StringComparison.Ordinal)
                .Replace("_", "\\_", StringComparison.Ordinal);
            var pattern = $"%{term}%";
            tickets = tickets.Where(ticket =>
                EF.Functions.Like(ticket.Reference, pattern, "\\") ||
                EF.Functions.Like(ticket.CustomerName, pattern, "\\") ||
                EF.Functions.Like(ticket.Subject, pattern, "\\"));
        }

        return await tickets
            .OrderByDescending(ticket => ticket.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<SupportTicket?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.SupportTickets
            .AsNoTracking()
            .Include(ticket => ticket.Notes)
            .SingleOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);

    public async Task<TicketNote> AddNoteAsync(
        int supportTicketId,
        string content,
        string addedBy,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(addedBy);

        if (content.Length > 2000 || addedBy.Length > 120)
        {
            throw new ArgumentOutOfRangeException(nameof(content), "Ticket note details exceed the allowed length.");
        }

        var ticketExists = await dbContext.SupportTickets
            .AnyAsync(ticket => ticket.Id == supportTicketId, cancellationToken);

        if (!ticketExists)
        {
            throw new KeyNotFoundException($"Support ticket {supportTicketId} was not found.");
        }

        var note = new TicketNote
        {
            SupportTicketId = supportTicketId,
            Content = content.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            AddedBy = addedBy.Trim()
        };

        dbContext.TicketNotes.Add(note);
        await dbContext.SaveChangesAsync(cancellationToken);
        return note;
    }
}
