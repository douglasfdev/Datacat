using DataCat.Core.Domain.Contracts;

namespace DataCat.Core.Domain.Modules.Entities.Extensions;

public class BaseEntity : IBaseEntity
{
    public int Id { get; set; }
    public Ulid CorrelationId { get; set; }
    public TimeOnly CreatedAt { get; set; }
    public TimeOnly UpdatedAt { get; set; }
    public TimeOnly DeletedAt { get; set; }
}