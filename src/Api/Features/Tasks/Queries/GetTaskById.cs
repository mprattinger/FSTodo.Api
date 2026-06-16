using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.CQRS.Interfaces;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Features.Tasks.Queries;

public static class GetTaskById
{
    public record Query(Guid Id) : IQuery<TodoTask?>;

    internal sealed class Handler(ITaskRepository taskRepository) : IQueryHandler<Query, TodoTask?>
    {
        public async Task<ErrorOr<TodoTask?>> Handle(Query query, CancellationToken cancellationToken)
        {
            var task = await taskRepository.GetByIdAsync(query.Id, cancellationToken);

            return task;
        }
    }
}
