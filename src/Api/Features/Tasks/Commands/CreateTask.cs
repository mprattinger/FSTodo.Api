using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.CQRS.Interfaces;
using FluentValidation;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Features.Tasks.Commands;

public static class CreateTask
{
    public record Command(string Title, string? Description) : ICommand<TodoTask>;

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(100);
        }
    }

    internal sealed class Handler(ITaskRepository taskRepository,
                                  IUnitOfWork unitOfWork) : ICommandHandler<Command, TodoTask>
    {
        public async Task<ErrorOr<TodoTask>> Handle(Command command, CancellationToken cancellationToken)
        {
            var task = new TodoTask(command.Title, command.Description);

            await taskRepository.AddAsync(task, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return task;
        }
    }
}
