using BlazorStackDemo.Core.Entities;
using BlazorStackDemo.Web.Data;
using BlazorStackDemo.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BlazorStackDemo.Tests;

public sealed class SupportTicketOperationsTests
{
    [Fact]
    public async Task SearchAsync_FindsTicketBySubjectIgnoringCase()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var dbContext = new ApplicationDbContext(options);
        await dbContext.Database.EnsureCreatedAsync();
        dbContext.SupportTickets.Add(CreateTicket());
        await dbContext.SaveChangesAsync();

        var service = new SupportTicketOperations(dbContext);
        var results = await service.SearchAsync("PASSWORD");

        Assert.Single(results);
        Assert.Equal("SUP-1042", results[0].Reference);
    }

    [Fact]
    public async Task AddNoteAsync_PersistsNoteAgainstTicket()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var dbContext = new ApplicationDbContext(options);
        await dbContext.Database.EnsureCreatedAsync();
        var ticket = CreateTicket();
        dbContext.SupportTickets.Add(ticket);
        await dbContext.SaveChangesAsync();

        var service = new SupportTicketOperations(dbContext);
        var note = await service.AddNoteAsync(ticket.Id, "Sent an updated password reset link.", "Demo Support Agent");

        Assert.Equal(ticket.Id, note.SupportTicketId);
        Assert.Equal("Demo Support Agent", note.AddedBy);
        Assert.Single(await dbContext.TicketNotes.ToListAsync());
    }

    [Fact]
    public async Task AddNoteAsync_RejectsMissingTicket()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var dbContext = new ApplicationDbContext(options);
        await dbContext.Database.EnsureCreatedAsync();

        var service = new SupportTicketOperations(dbContext);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.AddNoteAsync(999, "A valid note for the ticket.", "Demo Support Agent"));
    }

    private static SupportTicket CreateTicket() => new()
    {
        Reference = "SUP-1042",
        CustomerName = "Mina Patel",
        Subject = "Unable to reset account password",
        Description = "The password reset link expires before it can be used.",
        Status = "Open",
        Priority = TicketPriority.High,
        CreatedAtUtc = DateTime.UtcNow,
        AssignedTo = "Jordan Lee"
    };
}
