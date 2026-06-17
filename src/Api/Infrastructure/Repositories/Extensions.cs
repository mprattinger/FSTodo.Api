using FSTodo.Api.Common.Interfaces;
using FSTodo.Api.Infrastructure.Persistance;

namespace FSTodo.Api.Infrastructure.Repositories;

public static class Extensions
{
    public static TBuilder AddRepositories<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddScoped<IPomodoroRepository, PomodoroRepository>();
        builder.Services.AddScoped<ITaskRepository, TaskRepository>();

        builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<FSTodoDbContext>());

        return builder;
    }
}