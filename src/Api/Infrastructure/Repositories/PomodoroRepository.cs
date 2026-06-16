using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Interfaces;
using FSTodo.Api.Infrastructure.Persistance;

namespace FSTodo.Api.Infrastructure.Repositories;

internal class PomodoroRepository(FSTodoDbContext context) : Repository<PomodoroRun>(context), IPomodoroRepository
{

}