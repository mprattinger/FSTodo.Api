using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.CQRS.Interfaces;
using FluentValidation;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Features.Pomodoro.Commands;

public static class Start
{
    public record Command(Guid TaskId, int Duration) : ICommand<PomodoroRun>;

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.TaskId).NotEmpty();
            RuleFor(x => x.Duration).GreaterThan(0).WithMessage("Duration must be greater than 0");
        }
    }

    internal sealed class Handler(IPomodoroRepository pomodoroRepository,
                                  IUnitOfWork unitOfWork,
                                  IDateTimeProvider dateTimeProvider) : ICommandHandler<Command, PomodoroRun>
    {
        public async Task<ErrorOr<PomodoroRun>> Handle(Command command, CancellationToken cancellationToken)
        {
            var run = new PomodoroRun(command.TaskId, dateTimeProvider.UtcDateTimeNow, command.Duration);

            await pomodoroRepository.AddAsync(run, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return run;
        }
    }
}