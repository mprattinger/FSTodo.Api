using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Interfaces;
using FSTodo.Api.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace FSTodo.Api.Infrastructure.Repositories;

public class TaskRepository : Repository<TodoTask>, ITaskRepository
{
    private readonly FSTodoDbContext _context;
    private readonly IDateTimeProvider _dateTimeProvider;

    public TaskRepository(FSTodoDbContext context, IDateTimeProvider dateTimeProvider) : base(context)
    {
        _context = context;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<List<TodoTask>> GetActiveTasksAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
                        .Where(t => t.Status == Common.Domains.TaskStatus.Active)
                        .OrderByDescending(t => t.CreatedAt)
                        .ToListAsync(cancellationToken);
    }

    public async Task<List<TodoTask>> GetActiveTasksByDateAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
                        .Where(t => t.AssignedDate == date && t.Status != Common.Domains.TaskStatus.Completed)
                        .OrderBy(t => t.CreatedAt)
                        .ToListAsync(cancellationToken);
    }

    public async Task<TodoTask?> GetAssignedTaskByDateAsync(Guid id, DateOnly date, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
                    .FirstOrDefaultAsync(t => t.Id == id && t.AssignedDate == date, cancellationToken);
    }

    public async Task<List<TodoTask>> GetCompletedTasksAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
                        .Where(t => t.Status == Common.Domains.TaskStatus.Completed)
                        .OrderByDescending(t => t.CompletedAt)
                        .ToListAsync(cancellationToken);
    }

    public async Task<List<TodoTask>> GetUnfinishedTasks(CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
                    .Where(t => t.Status != Common.Domains.TaskStatus.Completed && t.AssignedDate < _dateTimeProvider.UtcDateOnly)
                    .ToListAsync(cancellationToken);
    }
}
