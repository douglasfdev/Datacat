namespace DataCat.Core.Domain.Abstractions.Contracts;

public interface ICommand
{
    DateTimeOffset Timestamp { get; }
}