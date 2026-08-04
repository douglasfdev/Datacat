namespace DataCat.Core.Domain.Contracts;

public interface IBaseEntity
{
    public int Id { get; set; }
    public Ulid CorrelationId { get; set; }
    public TimeOnly CreatedAt { get; set; }
    public TimeOnly UpdatedAt { get; set; }
    public TimeOnly DeletedAt { get; set; }
}