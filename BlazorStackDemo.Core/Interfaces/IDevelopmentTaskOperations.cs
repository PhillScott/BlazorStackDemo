using BlazorStackDemo.Core.Entities;

namespace BlazorStackDemo.Core.Interfaces;

public interface IDevelopmentTaskOperations
{
    Task<IReadOnlyList<DevelopmentTask>> GetBacklogAsync(
        string? searchTerm = null,
        CancellationToken cancellationToken = default);
}
