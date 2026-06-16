using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.CQRS.Interfaces;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Features.Tasks.Queries;

public static class GetCompleteTasks
{
    public record Query() : IQuery<List<TodoTask>>;

    internal sealed class Handler(ITaskRepository taskRepository) : IQueryHandler<Query, List<TodoTask>>
    {
        public async Task<ErrorOr<List<TodoTask>>> Handle(Query query, CancellationToken cancellationToken)
        {
            var tasks = await taskRepository.GetCompletedTasksAsync(cancellationToken);

            return tasks.ToList();
        }
    }
}
