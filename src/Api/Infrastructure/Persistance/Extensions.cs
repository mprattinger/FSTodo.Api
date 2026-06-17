namespace FSTodo.Api.Infrastructure.Persistance;

public static class Extensions
{
    public static TBuilder AddPersistance<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.AddNpgsqlDbContext<FSTodoDbContext>("tododb");

        return builder;
    }
}