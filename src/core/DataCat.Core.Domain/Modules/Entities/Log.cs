using DataCat.Core.Domain.Aggregates;

namespace DataCat.Core.Domain.Modules.Entities;

public class Log : AggregateRoot
{
    public string Text { get; set; } = string.Empty;
    public string? Object { get; set; }
}