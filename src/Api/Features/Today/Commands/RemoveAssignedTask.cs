using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.CQRS.Interfaces;
using FluentValidation;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Features.Today.Commands;

public static class RemoveAssignedTask
{
    public record Command(Guid TaskId) : ICommand<Success>;

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.TaskId).NotEmpty();
        }
    }

    internal sealed class Handler(ITaskRepository taskRepository,
                                  IUnitOfWork unitOfWork) : ICommandHandler<Command, Success>
    {
        public async Task<ErrorOr<Success>> Handle(Command command, CancellationToken cancellationToken)
        {
            //var existing = await taskRepository.GetAssignedTaskByDateAsync(command.TaskId, dateTimeProvider.UtcDateOnly, cancellationToken);

            //if (existing is not null)
            //    return existing;

            var task = await taskRepository.GetByIdAsync(command.TaskId, cancellationToken);
            if (task is null)
            {
                return Error.NotFound("TASK_NOT_FOUND", $"Task with Id {command.TaskId} not found");
            }

            task.Unassign();
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success;
        }
    }
}