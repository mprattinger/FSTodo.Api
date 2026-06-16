using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.CQRS.Interfaces;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Features.Today.Queries;

public static class GetTodayTasks
{
    public record Query() : IQuery<List<TodoTask>>;

    internal sealed class Handler(ITaskRepository taskRepository,
                                  IDateTimeProvider dateTimeProvider) : IQueryHandler<Query, List<TodoTask>>
    {
        public async Task<ErrorOr<List<TodoTask>>> Handle(Query query, CancellationToken cancellationToken)
        {
            var result = await taskRepository.GetActiveTasksByDateAsync(dateTimeProvider.UtcDateOnly, cancellationToken);
            return result.ToList();
        }
    }
}