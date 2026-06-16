using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.CQRS.Interfaces;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Features.Pomodoro.Queries;

public static class GetRunById
{
    public record Query(Guid Id) : IQuery<PomodoroRun?>;

    internal sealed class Handler(IPomodoroRepository pomodoroRepository) : IQueryHandler<Query, PomodoroRun?>
    {
        public async Task<ErrorOr<PomodoroRun?>> Handle(Query query, CancellationToken cancellationToken)
        {
            var run = await pomodoroRepository.GetByIdAsync(query.Id, cancellationToken);
            return run;
        }
    }
}