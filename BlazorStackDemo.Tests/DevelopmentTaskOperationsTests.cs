using BlazorStackDemo.Core.Entities;
using BlazorStackDemo.Web.Data;
using BlazorStackDemo.Web.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BlazorStackDemo.Tests;

public sealed class DevelopmentTaskOperationsTests
{
    [Fact]
    public async Task GetBacklogAsync_SearchesTasksAndPlacesCompletedItemsLast()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var dbContext = new ApplicationDbContext(options);
        await dbContext.Database.EnsureCreatedAsync();
        dbContext.DevelopmentTasks.AddRange(
            CreateTask("DEV-201", "Add API health checks", "To do"),
            CreateTask("DEV-202", "Complete API documentation", "Done"));
        await dbContext.SaveChangesAsync();

        var service = new DevelopmentTaskOperations(dbContext);
        var filtered = await service.GetBacklogAsync("HEALTH");
        var allTasks = await service.GetBacklogAsync();

        Assert.Single(filtered);
        Assert.Equal("DEV-201", filtered[0].Key);
        Assert.Equal(["To do", "Done"], allTasks.Select(task => task.Status));
    }

    private static DevelopmentTask CreateTask(string key, string title, string status) => new()
    {
        Key = key,
        Title = title,
        Project = "Platform API",
        Assignee = "Demo Engineer",
        Status = status,
        Priority = TaskPriority.Normal,
        StoryPoints = 3,
        DueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
        UpdatedAtUtc = DateTime.UtcNow
    };
}
