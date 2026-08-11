namespace DataCat.Core.Domain.Contracts;

public interface IBaseEntity
{
    public int Id { get; set; }
    public Ulid CorrelationId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}