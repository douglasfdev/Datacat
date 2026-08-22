using DataCat.Core.Domain.Aggregates;
using DataCat.Core.Domain.Enums;

namespace DataCat.Core.Domain.Modules.Entities;

public class LogStruct : AggregateRoot
{
    public string Source { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; } = DateTime.Now;
    public Ulid Tenant { get; set; } = Ulid.Empty;
    public Log Log { get; set; } = new();
    public string Environment { get; set; } = string.Empty;
    public ELevel Levels { get; set; }

    public static LogStruct Create(string source, Log log, string environment, ELevel levels, Ulid? tenant = null)
        => new()
        {
            Source = source,
            Log = log,
            Environment = environment,
            Levels = levels,
            Tenant = tenant ?? Ulid.Empty
        };
}