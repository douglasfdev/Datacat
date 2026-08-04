using DataCat.Core.Domain.Enums;
using DataCat.Core.Domain.Modules.Entities.Extensions;

namespace DataCat.Core.Domain.Modules.Entities;

public class LogStruct : BaseEntity
{
    public string Type { get; set; } = string.Empty;
    public TimeOnly OccurredAt { get; set; } = TimeOnly.FromDateTime(DateTime.Now);
    public Ulid Tenant { get; set; } = Ulid.Empty;
    public Log Log { get; set; } = new();
    public string Environment { get; set; } = string.Empty;
    public ELevel Levels { get; set; }
}