namespace BlazorStackDemo.Core.Entities;

public sealed class DevelopmentTask
{
    public int Id { get; set; }
    public required string Key { get; set; }
    public required string Title { get; set; }
    public required string Project { get; set; }
    public required string Assignee { get; set; }
    public required string Status { get; set; }
    public TaskPriority Priority { get; set; }
    public int StoryPoints { get; set; }
    public DateOnly DueDate { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public enum TaskPriority
{
    Low,
    Normal,
    High,
    Urgent
}
