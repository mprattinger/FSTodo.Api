using FSTodo.Api.Common.Abstractions;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Common.Domains;

public class PomodoroRun : AggregateRoot
{
    public Guid TaskId { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? FinishedAt { get; private set; }
    public int DurationMinutes { get; private set; }
    public bool WasCompleted { get; private set; }
    public bool TaskMarkedDoneAfter { get; private set; }

    public TodoTask Task { get; private set; } = null!;

    public PomodoroRun(Guid taskId, DateTime started, int duration, Guid? id = null) : base(id ?? Guid.CreateVersion7())
    {
        TaskId = taskId;
        StartedAt = started;
        DurationMinutes = duration;
        WasCompleted = false;
        TaskMarkedDoneAfter = false;
    }

    public void CompleteRun(IDateTimeProvider dateTimeProvider)
    {
        FinishedAt = dateTimeProvider.UtcDateTimeNow;
        WasCompleted = true;
    }

    public void AbandonRun(IDateTimeProvider dateTimeProvider)
    {
        FinishedAt = dateTimeProvider.UtcDateTimeNow;
        WasCompleted = false;
    }

    public void MarkTaskDoneAfterRun()
    {
        TaskMarkedDoneAfter = true;
    }

    protected PomodoroRun() { }
}