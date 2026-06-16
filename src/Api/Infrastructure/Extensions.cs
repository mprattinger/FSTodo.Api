using FSTodo.Api.Common.Interfaces;
using FSTodo.Api.Infrastructure.Clock;
using FSTodo.Api.Infrastructure.Persistance;

namespace FSTodo.Api.Infrastructure;

public static class Extensions
{
    public static TBuilder AddInfrastructure<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.AddPersistance();

        builder.Services.AddTransient<IDateTimeProvider, DateTimeProvider>();

        return builder;
    }
}