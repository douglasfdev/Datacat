using System.Text;
using System.Text.Json;
using DataCat.Core.Domain.Contracts.Envelopes;
using DataCat.Core.Domain.Contracts.Services;
using DataCat.Core.Domain.Modules.Events.Envelopes;
using Microsoft.Extensions.Logging;

namespace DataCat.Core.Application.Ports.EventSourcing;

/// <summary>
/// Handler para processar eventos de logger do Outbox Pattern.
/// Usa LoggerService do Domain para a lógica de negócio.
/// </summary>
public class LoggerOutboxHandler(
    ILogger<LoggerOutboxHandler> logger,
    ILoggerService service
) : IOutboxHandler
{
    public bool CanHandle(string messageType)
    {
        return messageType.Equals("logger.created", StringComparison.OrdinalIgnoreCase) ||
               messageType.Equals("logger.updated", StringComparison.OrdinalIgnoreCase);
    }

    public async Task HandleAsync(OutboxEnvelope envelope, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "[LOGGER OUTBOX HANDLER] Processing logger event: Id={Id}, Type={Type}",
            envelope.Id, envelope.MessageType);

        if (envelope.Data is null)
        {
            logger.LogWarning("[LOGGER OUTBOX HANDLER] No data in envelope");
            return;
        }

        try
        {
            var loggerData = JsonSerializer.Deserialize<LoggerEventData>(
                Encoding.UTF8.GetString(envelope.Data));

            if (loggerData is null)
            {
                logger.LogWarning("[LOGGER OUTBOX HANDLER] Failed to deserialize logger data");
                return;
            }

            switch (envelope.MessageType?.ToLowerInvariant())
            {
                case "logger.created":
                    await HandleLoggerCreated(loggerData, cancellationToken);
                    break;
                
                case "logger.updated":
                    await HandleLoggerUpdated(loggerData, cancellationToken);
                    break;
                
                default:
                    logger.LogWarning(
                        "[LOGGER OUTBOX HANDLER] Unknown message type: {MessageType}",
                        envelope.MessageType);
                    break;
            }
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "[LOGGER OUTBOX HANDLER] JSON deserialization error");
            throw;
        }
    }

    private async Task HandleLoggerCreated(LoggerEventData data, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(data.CorrelationId))
        {
            logger.LogWarning("[LOGGER OUTBOX HANDLER] CorrelationId is required");
            return;
        }

        if (!Ulid.TryParse(data.CorrelationId, out var correlationId))
        {
            logger.LogWarning("[LOGGER OUTBOX HANDLER] Invalid CorrelationId format: {CorrelationId}", data.CorrelationId);
            return;
        }

        var loggerService = await service.GetLoggerByCorrelationId(correlationId, cancellationToken);

        if (loggerService is not null)
        {
            logger.LogInformation(
                "[LOGGER OUTBOX HANDLER] Logger found: CorrelationId={CorrelationId}, Level={Level}",
                correlationId, loggerService.Levels.ToString());
        }
        else
        {
            logger.LogInformation(
                "[LOGGER OUTBOX HANDLER] Logger not found for CorrelationId: {CorrelationId}",
                correlationId);
        }
    }

    private async Task HandleLoggerUpdated(LoggerEventData data, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "[LOGGER OUTBOX HANDLER] Logger update not implemented yet: CorrelationId={CorrelationId}",
            data.CorrelationId);
        
        await Task.CompletedTask;
    }

    /// <summary>
    /// DTO para dados do evento de logger
    /// </summary>
    private record LoggerEventData
    {
        public string CorrelationId { get; init; } = string.Empty;
        public string? Level { get; init; }
        public string? Message { get; init; }
    }
}