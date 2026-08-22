namespace DataCat.Core.Application.Ports.Handlers;

/// <summary>
/// Interface genérica para estratégias de consumo de eventos do Outbox Pattern.
/// Implementações específicas devem herdar desta interface para processar tipos específicos de eventos.
/// </summary>
/// <typeparam name="T">Tipo do envelope de evento que implementa IOutboxEnvelope</typeparam>
public interface IConsumerStrategy<T> where T : class
{
    /// <summary>
    /// Processa o evento recebido do outbox de forma assíncrona.
    /// </summary>
    /// <param name="message">Envelope do evento a ser processado</param>
    /// <param name="cancellationToken">Token de cancelamento</param>
    /// <returns>Task representando a operação assíncrona</returns>
    Task HandleAsync(T message, CancellationToken cancellationToken = default);
}
