using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.CQRS.Interfaces;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Features.Today.Commands;

public static class CarryTasksForward
{
    public record Command : ICommand<Success>;

    internal sealed class Handler(ITaskRepository taskRepository,
                                  IUnitOfWork unitOfWork,
                                  IDateTimeProvider dateTimeProvider) : ICommandHandler<Command, Success>
    {
        public async Task<ErrorOr<Success>> Handle(Command command, CancellationToken cancellationToken)
        {
            var unfinished = await taskRepository.GetUnfinishedTasks(cancellationToken);

            foreach (var task in unfinished)
            {
                task.Assign(dateTimeProvider);
            }

            if (unfinished.Count > 0)
                await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success;
        }
    }
}