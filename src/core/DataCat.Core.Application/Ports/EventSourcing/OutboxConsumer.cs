using DataCat.Core.Application.Ports.Handlers;
using DataCat.Core.Domain.Contracts.Envelopes;
using DataCat.Core.Domain.Contracts.Repositories;
using DataCat.Core.Domain.Modules.Events.Envelopes;
using Microsoft.Extensions.Logging;

namespace DataCat.Core.Application.Ports.EventSourcing;

/// <summary>
/// Consumidor genérico e agnóstico para o Outbox Pattern.
/// Recebe eventos do tipo IOutboxEnvelope e os despacha para os handlers apropriados.
/// </summary>
public class OutboxConsumer(
    ILogger<OutboxConsumer> logger,
    INoSqlRepository<OutboxEnvelope> outboxRepository,
    IOutboxEventDispatcher eventDispatcher
)
{
    /// <summary>
    /// Processa o evento recebido do outbox.
    /// 1. Recupera o envelope completo do repositório
    /// 2. Valida os dados do envelope
    /// 3. Despacha para o handler apropriado via dispatcher
    /// 4. Atualiza o status do envelope
    /// </summary>
    public async Task HandleAsync(IOutboxEnvelope message, CancellationToken cancellationToken = default)
    {
        // Recupera o envelope completo do repositório NoSQL
        var envelope = await outboxRepository.GetByIdAsync(message.Id);
        
        if (envelope is null)
        {
            logger.LogWarning(
                "[OUTBOX CONSUMER] Envelope not found: Id={Id}, Type={Type}, CreatedAt={CreatedAt}",
                message.Id, message.MessageType, message.CreatedAt);
            return;
        }

        // Valida se há dados no envelope
        if (envelope.Data is null)
        {
            logger.LogWarning(
                "[OUTBOX CONSUMER] No data in envelope: Id={Id}, Type={Type}, CreatedAt={CreatedAt}",
                envelope.Id, envelope.MessageType, envelope.CreatedAt);
            return;
        }

        // Verifica se o envelope já foi processado
        if (envelope.Sent)
        {
            logger.LogInformation(
                "[OUTBOX CONSUMER] Envelope already processed: Id={Id}, Type={Type}, SentAt={SentAt}",
                envelope.Id, envelope.MessageType, envelope.SentAt);
            return;
        }

        logger.LogInformation(
            "[OUTBOX CONSUMER] Processing envelope: Id={Id}, Type={Type}, CreatedAt={CreatedAt}",
            envelope.Id, envelope.MessageType, envelope.CreatedAt);

        try
        {
            // Despacha o evento para o handler apropriado de forma agnóstica
            await eventDispatcher.DispatchAsync(envelope, cancellationToken);

            // Atualiza o status do envelope como processado
            envelope.SetSent(true, DateTime.UtcNow);
            envelope.Status = "Processed";
            
            await outboxRepository.UpdateAsync(envelope.Id, envelope);
            
            logger.LogInformation(
                "[OUTBOX CONSUMER] Envelope processed successfully: Id={Id}, Type={Type}",
                envelope.Id, envelope.MessageType);
        }
        catch (Exception ex)
        {
            // Incrementa tentativas em caso de erro
            envelope.IncrementAttempts(1, DateTime.UtcNow);
            envelope.Status = "Failed";
            
            await outboxRepository.UpdateAsync(envelope.Id, envelope);
            
            logger.LogError(ex,
                "[OUTBOX CONSUMER] Error processing envelope: Id={Id}, Type={Type}, Attempts={Attempts}",
                envelope.Id, envelope.MessageType, envelope.Attempts);
            
            throw;
        }
    }
}
