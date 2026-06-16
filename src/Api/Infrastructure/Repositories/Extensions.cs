using FSTodo.Api.Common.Interfaces;

namespace FSTodo.Api.Infrastructure.Repositories;

public static class Extensions
{
    public static TBuilder AddInfrastructure<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddScoped<IPomodoroRepository, PomodoroRepository>();
        builder.Services.AddScoped<ITaskRepository, TaskRepository>();

        return builder;
    }
}