using FlintSoft.CQRS.Events;
using FSTodo.Api.Common.Abstractions;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Exceptions;
using FSTodo.Api.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace FSTodo.Api.Infrastructure.Persistance;

public class FSTodoDbContext(DbContextOptions<FSTodoDbContext> options, IDateTimeProvider dateTimeProvider, IDomainEventDispatcher? dispatcher) : DbContext(options), IUnitOfWork
{
    public DbSet<TodoTask> Tasks => Set<TodoTask>();
    public DbSet<PomodoroRun> PomodoroRuns => Set<PomodoroRun>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Guid → TEXT
        modelBuilder.Entity<TodoTask>()
            .Property(e => e.Id)
            .HasConversion<string>();
        // DateOnly → TEXT (yyyy-MM-dd)
        modelBuilder.Entity<TodoTask>()
            .Property(e => e.AssignedDate)
            .HasConversion(
                v => v.HasValue
                    ? v.Value.ToString("yyyy-MM-dd")
                    : null,
                v => !string.IsNullOrEmpty(v)
                    ? DateOnly.ParseExact(v, "yyyy-MM-dd")
                    : (DateOnly?)null);

        // TaskStatus enum → string
        modelBuilder.Entity<TodoTask>()
            .Property(e => e.Status)
            .HasConversion<string>();

        modelBuilder.Entity<PomodoroRun>()
            .Property(e => e.Id)
            .HasConversion<string>();
        modelBuilder.Entity<PomodoroRun>()
            .Property(e => e.TaskId)
            .HasConversion<string>();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var utcNow = dateTimeProvider.UtcDateTimeNow;

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property(nameof(Entity.CreatedAt)).CurrentValue = utcNow;
                    entry.Property(nameof(Entity.UpdatedAt)).CurrentValue = utcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property(nameof(Entity.UpdatedAt)).CurrentValue = utcNow;
                }
            }

            var result = await base.SaveChangesAsync(cancellationToken);

            await PublishDomainEventsAsync(cancellationToken);

            return result;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyException("Concurrency exception occured!", ex);
        }
    }

    private async Task PublishDomainEventsAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = ChangeTracker
            .Entries<Entity>()
            .Select(e => e.Entity)
            .SelectMany(e =>
            {
                var events = e.DomainEvents.ToList();
                e.ClearDomainEvents();
                return events;
            })
            .ToList();

        if (dispatcher is not null)
        {
            await dispatcher.DispatchAsync(domainEvents, cancellationToken);
        }
    }
}
