using DataCat.Core.Domain.Modules.Events.Envelopes;

namespace DataCat.Core.Domain.Contracts.Envelopes;

/// <summary>
/// Interface para despachar eventos do Outbox para seus respectivos handlers.
/// Resolução em tempo de compilação sem reflection.
/// </summary>
public interface IOutboxEventDispatcher
{
    /// <summary>
    /// Despacha um envelope do outbox para o handler apropriado baseado no MessageType.
    /// </summary>
    /// <param name="envelope">Envelope do evento a ser processado</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Task representando a operação assíncrona</returns>
    Task DispatchAsync(OutboxEnvelope envelope, CancellationToken cancellationToken = default);
}
