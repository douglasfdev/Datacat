using DataCat.Adapters.Infrastructure.Modules.NoSql.Context;
using DataCat.Core.Domain.Contracts.Repositories;
using DataCat.Core.Domain.Modules.Events.Envelopes;
using Wolverine;

namespace DataCat.Adapters.Infrastructure.Middlewares;

public static class IdempotencyMiddleware
{
    public static async Task<HandlerContinuation> Before(
        Envelope envelope, 
        IMongoContext context, 
        INoSqlRepository<InboxMessage> inboxRepo)
    {
        var session = await context.StartSessionAsync();
        session.StartTransaction();

        var alreadyProcessed = await inboxRepo.GetByIdAsync(envelope.Id.ToString()) != null;

        if (alreadyProcessed)
        {
            await session.CommitTransactionAsync();
            return HandlerContinuation.Stop; 
        }

        return HandlerContinuation.Continue;
    }

    public static async Task After(
        Envelope envelope, 
        IMongoContext context, 
        INoSqlRepository<InboxMessage> inboxRepo,
        CancellationToken cancellationToken)
    {
        await inboxRepo.AddAsync(new InboxMessage(DateTime.UtcNow, false, 0), cancellationToken);

        if (context.Session is { IsInTransaction: true })
        {
            await context.Session.CommitTransactionAsync();
        }
    }
}