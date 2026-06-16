using FlintSoft.CQRS.Events;
using FSTodo.Api.Infrastructure.Clock;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FSTodo.Api.Infrastructure.Persistance;

public class AppDbContextFactory() : IDesignTimeDbContextFactory<FSTodoDbContext>
{
    public FSTodoDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<FSTodoDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Database=homedb;Username=home;Password=home");

        var dispatcher = new DesignTimeDispatcher();
        var dtp = new DateTimeProvider();

        return new FSTodoDbContext(optionsBuilder.Options, dtp, dispatcher);
    }

    public class DesignTimeDispatcher : IDomainEventDispatcher
    {
        public Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
        {
            // No-op implementation for design-time context
            return Task.CompletedTask;
        }
    }
}
