using FlintSoft.CQRS;

namespace FSTodo.Api.Common.Abstractions;

public abstract class Entity : DomainEventEntityBase
{
    public Guid Id { get; }

    public DateTime? CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    protected Entity(Guid id)
    {
        Id = id;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null || obj.GetType() != GetType())
        {
            return false;
        }

        return ((Entity)obj).Id == Id;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    protected Entity()
    {
    }

    public void UpdateTimestamp(DateTime updatedAt)
    {
        CreatedAt ??= updatedAt;
        UpdatedAt = updatedAt;
    }
}