using BlazorStackDemo.Core.Entities;
using BlazorStackDemo.Core.Interfaces;
using BlazorStackDemo.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorStackDemo.Web.Services;

public sealed class DevelopmentTaskOperations(ApplicationDbContext dbContext) : IDevelopmentTaskOperations
{
    public async Task<IReadOnlyList<DevelopmentTask>> GetBacklogAsync(
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var tasks = dbContext.DevelopmentTasks.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim()
                .Replace("\\", "\\\\", StringComparison.Ordinal)
                .Replace("%", "\\%", StringComparison.Ordinal)
                .Replace("_", "\\_", StringComparison.Ordinal);
            var pattern = $"%{term}%";
            tasks = tasks.Where(task =>
                EF.Functions.Like(task.Key, pattern, "\\") ||
                EF.Functions.Like(task.Title, pattern, "\\") ||
                EF.Functions.Like(task.Project, pattern, "\\") ||
                EF.Functions.Like(task.Assignee, pattern, "\\"));
        }

        return await tasks
            .OrderBy(task => task.Status == "Done")
            .ThenByDescending(task => task.Priority)
            .ThenBy(task => task.DueDate)
            .ToListAsync(cancellationToken);
    }
}
