# Outbox Pattern - Event Sourcing

## Visão Geral

Implementação agnóstica do padrão Outbox Pattern para Event Sourcing com resolução em tempo de compilação (sem reflection). Este padrão garante consistência de dados ao publicar eventos em um message broker, utilizando uma tabela/collection de outbox para armazenar eventos antes de enviá-los.

## Arquitetura

### Componentes Principais

1. **`IOutboxHandler`** - Interface para handlers específicos de eventos do outbox
2. **`IOutboxEventDispatcher`** - Interface para despachar eventos para handlers apropriados
3. **`OutboxEventDispatcher`** - Implementação com resolução em tempo de compilação usando DI
4. **`OutboxConsumer`** - Consumidor genérico que processa envelopes do outbox
5. **`OutboxEnvelope`** - Entidade que representa um evento armazenado no outbox

### Separação de Responsabilidades

- **Application Layer**: Apenas entrada (validation) e saída (output). Não contém lógica de negócio.
- **Domain Services**: Contém a lógica de negócio (ex: `LoggerService`)
- **Outbox Handlers**: Deserializam dados e chamam services do Domain

## Como Funciona

```
┌─────────────┐
│   Service   │
└──────┬──────┘
       │
       │ 1. Salva no DB + Cria OutboxEnvelope
       ▼
┌─────────────┐
│   Outbox    │ (MongoDB)
└──────┬──────┘
       │
       │ 2. Wolverine consome evento
       ▼
┌─────────────┐
│OutboxConsumer│
└──────┬──────┘
       │
       │ 3. Despacha via OutboxEventDispatcher
       ▼
┌─────────────┐
│  Dispatcher │ (Compile-time resolution)
└──────┬──────┘
       │
       │ 4. Resolve handler específico (CanHandle)
       ▼
┌─────────────┐
│  Handler    │ (IOutboxHandler)
└──────┬──────┘
       │
       │ 5. Chama Domain Service
       ▼
┌─────────────┐
│  Service    │ (Domain)
└─────────────┘
```

## Configuração

### 1. Injeção de Dependência

A configuração está incluída em `ApplicationDependencyInjectionLayer.cs`:

```csharp
// Registra o dispatcher de eventos do outbox
services.AddSingleton<IOutboxEventDispatcher, OutboxEventDispatcher>();

// Registra o consumidor genérico do outbox
services.AddTransient<OutboxConsumer>();

// Registra handlers específicos do outbox (compile-time resolution)
services.AddTransient<IOutboxHandler, LoggerOutboxHandler>();
```

### 2. Configurar Wolverine para consumir eventos

No `InfrastructureDependencyInjectionLayer.cs`, configure o listener:

```csharp
opts.ListenToRabbitQueue("outbox_queue")
    .DefaultIncomingMessage<OutboxEnvelope>();
```

## Criando Handlers Específicos

### Passo 1: Implementar IOutboxHandler

Crie uma classe que implementa `IOutboxHandler`:

```csharp
public class ProductOutboxHandler(
    ILogger<ProductOutboxHandler> logger,
    IProductService productService  // Service do Domain
) : IOutboxHandler
{
    public bool CanHandle(string messageType)
    {
        return messageType.Equals("product.created", StringComparison.OrdinalIgnoreCase) ||
               messageType.Equals("product.updated", StringComparison.OrdinalIgnoreCase);
    }

    public async Task HandleAsync(OutboxEnvelope envelope, CancellationToken cancellationToken = default)
    {
        // 1. Validar envelope
        if (envelope.Data is null) return;

        // 2. Deserializar dados
        var productData = JsonSerializer.Deserialize<ProductEventData>(
            Encoding.UTF8.GetString(envelope.Data));

        if (productData is null) return;

        // 3. Processar baseado no MessageType
        switch (envelope.MessageType?.ToLowerInvariant())
        {
            case "product.created":
                await HandleProductCreated(productData, cancellationToken);
                break;
            case "product.updated":
                await HandleProductUpdated(productData, cancellationToken);
                break;
        }
    }

    private async Task HandleProductCreated(ProductEventData data, CancellationToken cancellationToken)
    {
        // Chama o service do Domain para a lógica de negócio
        await productService.CreateProduct(data.Name, data.Price, cancellationToken);
    }
}
```

### Passo 2: Registrar o Handler no DI

No `ApplicationDependencyInjectionLayer.cs`:

```csharp
services.AddTransient<IOutboxHandler, ProductOutboxHandler>();
```

## Fluxo Completo

1. **Service cria evento**: O serviço salva a entidade no banco e cria um `OutboxEnvelope` com os dados do evento
2. **Envelope é persistido**: O envelope é salvo no MongoDB (outbox)
3. **Wolverine consome**: O Wolverine detecta o novo envelope e chama o `OutboxConsumer`
4. **Consumer valida**: O `OutboxConsumer` recupera o envelope completo e valida os dados
5. **Dispatcher despacha**: O `OutboxEventDispatcher` busca o handler que pode processar o `MessageType` (compile-time)
6. **Handler processa**: O handler específico deserializa os dados e chama o service do Domain
7. **Status atualizado**: O envelope é marcado como processado (`Sent = true`, `Status = "Processed"`)

## Vantagens desta Implementação

- **Sem Reflection**: Resolução em tempo de compilação usando DI e `CanHandle`
- **Type-safe**: Compile-time type checking
- **Performance**: Sem overhead de reflection
- **Separation of Concerns**: Handlers apenas deserializam e chamam services do Domain
- **Extensível**: Adicionar novos handlers é simples - basta implementar `IOutboxHandler`
- **Resiliente**: Tratamento de erros com incrementos de tentativas e status de falha
- **Idempotente**: Verifica se o envelope já foi processado antes de executar

## Exemplo de Uso

```csharp
// No service que cria o evento
public class ProductService
{
    private readonly INoSqlRepository<OutboxEnvelope> _outboxRepository;
    
    public async Task CreateProduct(CreateProductRequest request)
    {
        // 1. Salvar no banco de dados
        var product = Product.Create(request.Name, request.Price, ...);
        await _productRepository.AddAsync(product);
        await _productRepository.CommitAsync();
        
        // 2. Criar envelope do outbox
        var eventData = JsonSerializer.SerializeToUtf8Bytes(new ProductEventData
        {
            Name = request.Name,
            Price = request.Price,
            Description = request.Description
        });
        
        var envelope = new OutboxEnvelope(
            sent: false,
            attempts: 0,
            data: eventData,
            messageType: "product.created",
            status: "Initied"
        );
        
        // 3. Salvar no outbox
        await _outboxRepository.AddAsync(envelope);
    }
}
```

## Tratamento de Erros

O `OutboxConsumer` implementa tratamento automático de erros:

- Em caso de sucesso: `Sent = true`, `Status = "Processed"`
- Em caso de falha: `Attempts++`, `Status = "Failed"`, `LastAttempt = DateTime.UtcNow`

Logs são gerados em todos os casos para rastreabilidade.

## Considerações

- Resolução em tempo de compilação sem reflection
- O padrão assume que `OutboxEnvelope` é persistido em MongoDB (NoSQL)
- Handlers devem ser registrados como `Transient` no container de DI
- A lógica de negócio deve estar nos services do Domain, não nos handlers
- Application layer deve apenas tratar entrada (validation) e saída (output)
