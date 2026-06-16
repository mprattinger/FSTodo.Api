using FSTodo.Api.Common.Abstractions;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Common.Domains;

public enum TaskStatus { Active, Completed }

public class TodoTask : AggregateRoot
{
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskStatus Status { get; private set; } = TaskStatus.Active;
    public DateTime? CompletedAt { get; private set; }

    public DateOnly? AssignedDate { get; private set; }

    public int TotalPomodoroRuns { get; private set; }

    public TodoTask(string title, string? description = null, Guid? id = null) : base(id ?? Guid.CreateVersion7())
    {
        Title = title;
        Description = description;
    }

    public void Update(string title, string? description = null)
    {
        Title = title;
        Description = description;
    }

    public void Complete(IDateTimeProvider dateTimeProvider)
    {
        Status = TaskStatus.Completed;
        CompletedAt = dateTimeProvider.UtcDateTimeNow;
    }

    public void Assign(IDateTimeProvider dateTimeProvider)
    {
        AssignedDate = dateTimeProvider.UtcDateOnly;
    }

    public void Unassign()
    {
        AssignedDate = null;
    }

    public void IncrementPomodoroRuns()
    {
        TotalPomodoroRuns++;
    }

    protected TodoTask() { }
}