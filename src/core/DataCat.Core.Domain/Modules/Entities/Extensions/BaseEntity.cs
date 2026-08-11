using DataCat.Core.Domain.Contracts;

namespace DataCat.Core.Domain.Modules.Entities.Extensions;

public class BaseEntity : IBaseEntity, IEquatable<Ulid>, IEquatable<BaseEntity>
{
    public int Id { get; set; }
    public Ulid CorrelationId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }

    public bool Equals(Ulid other) => CorrelationId == other;

    public bool Equals(BaseEntity? other)
    {
        if (other is null) return false;
        return ReferenceEquals(this, other) || Id.Equals(other.Id);
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && Equals((BaseEntity)obj);
    }
    
    public override int GetHashCode() => HashCode.Combine(Id, IsDeleted, CreatedAt, UpdatedAt);
    
    public static bool operator ==(BaseEntity? left, BaseEntity? right) => Equals(left, right);

    public static bool operator !=(BaseEntity? left, BaseEntity? right) => !Equals(left, right);
}