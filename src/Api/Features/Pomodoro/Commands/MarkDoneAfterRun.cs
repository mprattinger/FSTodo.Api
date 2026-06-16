
using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.CQRS.Interfaces;
using FluentValidation;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Features.Pomodoro.Commands;

public static class MarkDoneAfterRun
{
    public record Command(Guid Id) : ICommand<PomodoroRun>;

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }

    internal sealed class Handler(IPomodoroRepository pomodoroRepository,
                                  ITaskRepository taskRepository,
                                  IUnitOfWork unitOfWork,
                                  IDateTimeProvider dateTimeProvider) : ICommandHandler<Command, PomodoroRun>
    {
        public async Task<ErrorOr<PomodoroRun>> Handle(Command command, CancellationToken cancellationToken)
        {
            var run = await pomodoroRepository.GetByIdAsync(command.Id, cancellationToken);
            if (run is null)
            {
                return Error.NotFound("POMODORO_RUN_NOT_FOUND", $"Pomodoro run with ID {command.Id} not found");
            }

            run.MarkTaskDoneAfterRun();

            var task = await taskRepository.GetByIdAsync(run.TaskId, cancellationToken);
            task?.Complete(dateTimeProvider);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return run;
        }
    }
}