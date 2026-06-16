namespace FSTodo.Api.Infrastructure.Persistance;

public static class Extensions
{
    public static TBuilder AddPersistance<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {

        return builder;
    }
}