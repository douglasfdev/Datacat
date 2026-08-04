using DataCat.Core.Domain.Modules.Entities.Extensions;

namespace DataCat.Core.Domain.Modules.Entities;

public class Log : BaseEntity
{
    public string Text { get; set; }
    public string Object { get; set; }
}