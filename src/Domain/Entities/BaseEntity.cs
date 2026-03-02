namespace Domain.Entities;

/// <summary>
/// Base class for all domain entities
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; }

    protected BaseEntity()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    public virtual bool Equals(BaseEntity? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return Id.Equals(other.Id) && GetType() == other.GetType();
    }

    public override bool Equals(object? obj) => Equals(obj as BaseEntity);

    public override int GetHashCode() => Id.GetHashCode() * 41;

    public static bool operator ==(BaseEntity? left, BaseEntity? right)
    {
        if (left is null ^ right is null)
            return false;

        return left?.Equals(right) ?? true;
    }

    public static bool operator !=(BaseEntity? left, BaseEntity? right) => !(left == right);
}
