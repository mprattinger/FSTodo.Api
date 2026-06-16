using FlintSoft.CQRS;
using FluentValidation;

namespace FSTodo.Api.Features;

public static class Extensions
{
    public static TBuilder AddFeatures<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddValidatorsFromAssembly(typeof(Extensions).Assembly);

        builder.AddFlintSoftCQRS(typeof(Extensions));

        return builder;
    }
}