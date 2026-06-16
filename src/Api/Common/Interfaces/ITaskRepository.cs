using FSTodo.Api.Common.Domains;

namespace FSTodo.Api.Common.Interfaces;

public interface ITaskRepository
{
    Task<List<TodoTask>> GetAsync(CancellationToken cancellationToken = default);

    Task<TodoTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(TodoTask entity, CancellationToken cancellationToken = default);

    void Delete(TodoTask entity);

    Task<List<TodoTask>> GetActiveTasksAsync(CancellationToken cancellationToken = default);

    Task<List<TodoTask>> GetCompletedTasksAsync(CancellationToken cancellationToken = default);

    Task<TodoTask?> GetAssignedTaskByDateAsync(Guid id, DateOnly date, CancellationToken cancellationToken = default);

    Task<List<TodoTask>> GetActiveTasksByDateAsync(DateOnly date, CancellationToken cancellationToken = default);

    Task<List<TodoTask>> GetUnfinishedTasks(CancellationToken cancellationToken = default);
}
