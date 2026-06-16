using FSTodo.Api.Common.Domains;

namespace FSTodo.Api.Common.Interfaces;

public interface IPomodoroRepository
{
    Task<PomodoroRun?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(PomodoroRun entity, CancellationToken cancellationToken = default);
}
