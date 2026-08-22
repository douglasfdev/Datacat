using DataCat.Core.Application.Ports.Handlers;
using DataCat.Core.Domain.Modules.Events.Envelopes;
using Microsoft.Extensions.Logging;

namespace DataCat.Core.Application.Ports.EventSourcing;

/// <summary>
/// Implementação do despachante de eventos do Outbox Pattern.
/// Resolução em tempo de compilação sem reflection.
/// </summary>
public class OutboxEventDispatcher(
    ILogger<OutboxEventDispatcher> logger,
    IEnumerable<IOutboxHandler> handlers
) : IOutboxEventDispatcher
{
    /// <summary>
    /// Despacha um envelope do outbox para o handler apropriado baseado no MessageType.
    /// Resolução em tempo de compilação usando DI.
    /// </summary>
    public async Task DispatchAsync(OutboxEnvelope envelope, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(envelope.MessageType))
        {
            logger.LogWarning("[OUTBOX DISPATCHER] MessageType is null or empty for envelope: {EnvelopeId}", envelope.Id);
            return;
        }

        // Busca o handler que pode processar este tipo de mensagem
        var handler = handlers.FirstOrDefault(h => h.CanHandle(envelope.MessageType));
        
        if (handler is null)
        {
            logger.LogWarning(
                "[OUTBOX DISPATCHER] No handler found for MessageType: {MessageType}, EnvelopeId: {EnvelopeId}",
                envelope.MessageType,
                envelope.Id);
            return;
        }

        logger.LogInformation(
            "[OUTBOX DISPATCHER] Dispatching envelope: {EnvelopeId}, MessageType: {MessageType}, Handler: {HandlerType}",
            envelope.Id,
            envelope.MessageType,
            handler.GetType().Name);

        try
        {
            await handler.HandleAsync(envelope, cancellationToken);
            
            logger.LogInformation(
                "[OUTBOX DISPATCHER] Envelope processed successfully: {EnvelopeId}, MessageType: {MessageType}",
                envelope.Id,
                envelope.MessageType);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "[OUTBOX DISPATCHER] Error processing envelope: {EnvelopeId}, MessageType: {MessageType}",
                envelope.Id,
                envelope.MessageType);
            throw;
        }
    }
}
