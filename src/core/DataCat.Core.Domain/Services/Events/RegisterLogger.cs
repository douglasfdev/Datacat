using System.Text;
using System.Text.Json;
using DataCat.Core.Domain.Contracts.Envelopes;
using DataCat.Core.Domain.Contracts.Repositories;
using DataCat.Core.Domain.Modules.Entities;
using DataCat.Core.Domain.Modules.Events.Envelopes;
using DataCat.Core.Domain.Services.Commands;
using Microsoft.Extensions.Logging;

namespace DataCat.Core.Domain.Services.Events;

public class RegisterLogger<T>(
    ILogger<RegisterLogger<T>> _logger,
    INoSqlRepository<OutboxEnvelope> _outboxRepository,
    IDatabaseGenericRepository<LogStruct> _repository
) : IConsumerStrategy<T> where T: class, IOutboxEnvelope
{
    public async Task HandleAsync(T message, CancellationToken cancellationToken = default)
    {
        var result = await _outboxRepository.GetByIdAsync(message.Id);
        if (result is null)
        {
            _logger.LogWarning("[OUTBOX] Envelope not found: {Id}", message.Id);
            return;
        }

        if (result.Data is null)
        {
            _logger.LogWarning("Not found data, [OUTBOX RELAY] Received event: Id={Id}, Type={Type}, OccurredAt={OccurredAt}",
                message.Id, message.MessageType, message.CreatedAt);
            return;
        }
        
        var logger = JsonSerializer.Deserialize<LoggerCommand.CreateLogger>(Encoding.UTF8.GetString(message.Data));
        if (logger is null)
        {
            _logger.LogWarning("[OUTBOX] Invalid logger data: {Id}", message.Id);
            return;
        }
        
        if (logger.Log is null)
        {
            _logger.LogWarning("[OUTBOX] Invalid logger data: {Id}", message.Id);
            return;
        }

        var newLogger = LogStruct.Create(logger.Source, logger.Log, logger.Environment, logger.Level);

        await _repository.AddAsync(newLogger, cancellationToken);
        
        _logger.LogInformation("[OUTBOX] Created logger: {Id}", newLogger.Id);
    }
}