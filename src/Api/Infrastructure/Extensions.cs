using FSTodo.Api.Common.Interfaces;
using FSTodo.Api.Infrastructure.Authentication;
using FSTodo.Api.Infrastructure.Clock;
using FSTodo.Api.Infrastructure.Persistance;
using FSTodo.Api.Infrastructure.Repositories;

namespace FSTodo.Api.Infrastructure;

public static class Extensions
{
    public static TBuilder AddInfrastructure<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.AddPersistance();
        builder.AddRepositories();
        builder.AddAuthentication();

        builder.Services.AddTransient<IDateTimeProvider, DateTimeProvider>();

        return builder;
    }
}