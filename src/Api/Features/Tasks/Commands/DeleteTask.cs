using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.CQRS.Interfaces;
using FluentValidation;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Features.Tasks.Commands;

public static class DeleteTask
{
    public record Command(Guid Id) : ICommand<Success>;

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }

    internal sealed class Handler(ITaskRepository taskRepository,
                                  IUnitOfWork unitOfWork) : ICommandHandler<Command, Success>
    {
        public async Task<ErrorOr<Success>> Handle(Command command, CancellationToken cancellationToken)
        {
            var task = await taskRepository.GetByIdAsync(command.Id, cancellationToken);
            if (task is null)
            {
                return Error.NotFound("TASK_NOT_FOUND", $"Task with Id {command.Id} not found");
            }

            taskRepository.Delete(task);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success;
        }
    }
}
