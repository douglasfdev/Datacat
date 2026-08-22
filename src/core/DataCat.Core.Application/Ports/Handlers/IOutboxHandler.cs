using DataCat.Core.Domain.Modules.Events.Envelopes;

namespace DataCat.Core.Application.Ports.Handlers;

/// <summary>
/// Interface para handlers específicos de eventos do Outbox Pattern.
/// Cada handler implementa a lógica de negócio para um tipo específico de MessageType.
/// Resolução em tempo de compilação sem reflection.
/// </summary>
public interface IOutboxHandler
{
    /// <summary>
    /// Verifica se este handler pode processar o tipo de mensagem especificado.
    /// </summary>
    /// <param name="messageType">Tipo da mensagem (ex: "logger.created", "product.updated")</param>
    /// <returns>True se o handler pode processar este tipo, false caso contrário</returns>
    bool CanHandle(string messageType);
    
    /// <summary>
    /// Processa o envelope do outbox.
    /// Implementa a lógica de negócio usando services do Domain.
    /// </summary>
    /// <param name="envelope">Envelope do evento a ser processado</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Task representando a operação assíncrona</returns>
    Task HandleAsync(OutboxEnvelope envelope, CancellationToken cancellationToken = default);
}
