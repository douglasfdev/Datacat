# Descrição do Projeto - Datacat

## Objetivo

Definir as regras de negócio e a arquitetura de referência para uma solução de observabilidade (foco inicial em **logs**) com **baixa latência**, **alta disponibilidade** e **impacto mínimo** nas aplicações clientes em .NET.

## Princípios e regras de negócio (não-negociáveis)

1. **Não bloquear a aplicação cliente**
    - A chamada de log (via `ILogger`) **não pode** esperar rede, disco ou confirmação de persistência.
    - O caminho “quente” do request deve executar em microssegundos: idealmente só **enfileirar em memória**.
2. **Perda controlada é melhor que latência imprevisível**
    - Em condições extremas (ex.: memória cheia), a plataforma deve permitir políticas explícitas:
        - Dropar logs menos importantes
        - Amostrar (sampling)
        - Degradar para modo “fire-and-forget”
    - A regra é **proteger o throughput do sistema de negócio**.
3. **Backpressure e isolamento de falhas**
    - Qualquer componente que persiste dados (banco) deve estar **isolado** do caminho de ingestão.
    - A ingestão deve sempre ter um “colchão” (fila/stream) para absorver picos.
4. **Multi-tenant e governança**
    - Toda mensagem de log deve carregar, no mínimo:
        - `tenant_id` (cliente/produto)
        - `service` / `application`
        - `data` (Objeto de Valor)
        - `environment` (prod, staging, dev)
        - `region` / `zone` (onde aplicável)
    - Precisamos de regras de:
        - Quota por tenant (EPS / bytes por segundo)
        - Retenção por tenant
        - Níveis permitidos (Debug/Info/Warn/Error/Fatal)
5. **Segurança e desacoplamento**
    - A aplicação cliente **não deve** ter credenciais diretas de brokers internos (Rabbit/NATS/Kafka).
    - A superfície pública deve ser um **Gateway** com autenticação, autorização e rate limit.
    - Trocas internas de tecnologia (ex.: broker) não podem exigir redeploy de todos os clientes.
6. **Observabilidade da própria observabilidade**
    - Métricas e alertas obrigatórios (por tenant e por serviço):
        - taxa de ingestão, latência p50/p95/p99
        - backlog/lag do broker
        - taxa de drop, taxa de retry, tamanho de batch
        - disponibilidade do gateway e dos workers
    - Logs e traces internos dos componentes também devem existir.

---

## Arquitetura (fase inicial)

### Visão geral do fluxo de dados

1. **Cliente .NET 10 (SDK/Sink)** coleta e bufferiza logs em memória
2. **Gateway de Ingestão** recebe (gRPC/UDP), valida e encaminha para mensageria
3. **Broker (fila/stream)** absorve picos e desacopla ingestão de persistência
4. **Ingestor/Worker** consome, enriquece, normaliza e grava no storage de logs
5. **Storage/Query** indexa/organiza para busca e agregações

---

## 1) Cliente: SDK / LoggerProvider / Serilog Sink

### Responsabilidades

- Capturar eventos de log do `ILogger`/Serilog
- **Enfileirar em memória** com custo mínimo
- Despachar em background em **lotes (batching)** para reduzir overhead de rede
- Aplicar políticas de retenção local e degradação

### Interface e experiência do desenvolvedor (DX)

- Instalação simples (NuGet) e configuração por `appsettings.json`
- Suporte a:
    - `ILogger` (Microsoft.Extensions.Logging)
    - Serilog (`Sink`)
- Configurações recomendadas:
    - `Endpoint` (Gateway)
    - `ApiKey`/token
    - `MinLevel`
    - `BatchSize`
    - `FlushIntervalMs`
    - `MaxQueueSize`
    - `DropPolicy` (DropNewest/DropOldest/BlockNever)
    - `EnableCompression` (quando aplicável)

### Buffer local (regra de ouro)

- Usar `Channel<LogEvent>` (`System.Threading.Channels`)
- O método `Log(...)` apenas faz `TryWrite`/`WriteAsync` com política “never block”
- Um ou mais workers em background:
    - acumulam até `BatchSize` ou `FlushInterval`
    - enviam via rede
    - lidam com retry com jitter/backoff (limitado)

### Transporte

**Opção A — gRPC (HTTP/2 + Protobuf)**

- Vantagens:
    - payload binário menor que JSON
    - alto throughput
    - suporta **client-side streaming** (conexão aberta e envio contínuo)
- Regras:
    - timeouts curtos
    - reconexão automática
    - compressão opcional (avaliar CPU vs rede)

**Opção B — UDP/IP**

- Vantagens:
    - latência mínima, sem handshake
- Trade-offs:
    - entrega não garantida
    - exige cuidados de fragmentação/MTU e observabilidade de perda
- Uso recomendado:
    - apenas para logs não críticos ou ambientes controlados

### Políticas de falha do cliente (business rules)

- Se gateway indisponível:
    - **não quebrar a app**
    - reter até `MaxQueueSize`, depois aplicar `DropPolicy`
- Definir claramente:
    - quais níveis podem ser dropados primeiro
    - se eventos “Error/Fatal” têm prioridade

---

## 2) Gateway de Ingestão (público)

### Responsabilidades

- Ser o **ponto único** exposto para clientes
- Terminar autenticação e autorização (por tenant)
- Validar payload e limites (tamanho, schema, nível)
- Aplicar rate limit / quota (EPS/bytes)
- Encaminhar rapidamente para o broker (sem escrever no banco)

### Requisitos não-funcionais

- **Altamente disponível** (múltiplas instâncias, balanceamento)
- **Baixa latência** no ack ao cliente
- Stateless (facilita scale-out)
- Circuit breakers e proteção contra overload

### Backpressure (proteção do sistema)

- O gateway **não** deve executar “heavy lifting”
- Ao receber o log:
    - valida o mínimo necessário
    - publica no broker
    - retorna ack rápido
- Quando o broker estiver pressionado:
    - aplicar shedding controlado (por tenant)
    - responder com códigos/erros que permitam o cliente degradar (sem travar)

---

## 3) Mensageria / Buffer central

### Função de negócio

- Desacoplar ingestão (real-time) de persistência (mais lenta)
- Absorver picos (spikes) sem derrubar o gateway
- Permitir reprocessamento/retentativa por consumidores

### Tecnologias (exemplos)

- **NATS**: excelente para alta performance, mensagens efêmeras e baixa latência
- **RabbitMQ**: consolidado, fácil operação, bom para filas tradicionais
- Regras de escolha:
    - throughput esperado
    - necessidade de retenção no broker
    - ordenação/particionamento por tenant
    - custos operacionais

### Regras operacionais

- Tópicos/streams por:
    - tenant e/ou ambiente e/ou serviço (dependendo do volume)
- DLQ (dead-letter) ou trilha de falhas para:
    - payload inválido
    - schema incompatível
    - eventos que excedem limites

---

## 4) Ingestor / Processamento e escrita

### Responsabilidades

- Consumir do broker
- Enriquecer e normalizar
- Persistir no storage de logs
- Produzir métricas internas (lag, tempo de processamento, drop, retry)

### Enriquecimento (exemplos)

- `region`, `zone`, `node`
- IP / origem (quando aplicável)
- correlação (trace/span ids se existirem)
- normalização de campos:
    - timestamps em UTC
    - tamanhos máximos de campos
    - sanitização/PII (quando necessário)

### Idempotência e duplicidade

- Em sistemas com retry, duplicidade acontece.
- Regras:
    - tolerar duplicatas no storage ou deduplicar com chave (`event_id`) quando viável
    - definir janela de deduplicação (custo vs benefício)

---

## 5) Storage e consulta de logs

### Requisitos de negócio

- Ingestão sustentada alta
- Compressão eficiente
- Busca rápida (full-text / filtros)
- Agregações por tempo (time-series-like)
- Retenção e expurgo por tenant

### Opções recomendadas

- **ClickHouse**
    - padrão forte para logs em larga escala
    - compressão excelente + SQL rápido
- **VictoriaLogs**
    - alternativa focada em logs, simples para certos cenários

### Modelagem mínima de dados

Campos recomendados (base):

- `timestamp`
- `tenant_id`
- `service`
- `environment`
- `level`
- `message`
- `exception` (quando existir)
- `attributes` (map/kv para labels)
- `trace_id` / `span_id` (quando existir)

---

## Contratos (alto nível)

### Contrato de ingestão (Protobuf)

- Mensagem `LogEvent` deve conter:
    - metadados do emitter (tenant/service/env/version)
    - dados do evento (timestamp, level, message, exception, properties)
- Mensagem `LogBatch`:
    - lista de `LogEvent`
    - `batch_id` (para rastreio)
    - `sent_at`

### Semântica de ack

- Ack do gateway significa:
    - “aceito para processamento” (publicado no broker) — não “persistido”
- Erros possíveis:
    - 401/403: auth/tenant inválido
    - 413: payload grande
    - 429: quota excedida
    - 5xx: indisponibilidade (cliente deve degradar sem travar)

---

## SLOs iniciais (sugestão)

- Disponibilidade do Gateway: 99.9%
- Latência de ingestão (cliente → ack): p95 < 50ms (ajustar por região)
- Durabilidade:
    - “melhor esforço” para Info/Debug sob overload
    - “prioridade” para Error/Fatal (ainda sem bloquear cliente)

---

## Limites e políticas (definir desde o início)

- Tamanho máximo por evento (ex.: 64KB)
- Tamanho máximo por batch (ex.: 1MB)
- EPS máximo por tenant (ex.: X/s)
- Retenção por tenant (ex.: 7/15/30 dias)
- Sampling (por nível, por endpoint, por serviço)
- Campos sensíveis (PII): mascaramento/remoção

---

## Por que não publicar no broker direto do cliente?

1. **Segurança:** exigiria distribuir credenciais do broker para todos os clientes
2. **Acoplamento:** trocar tecnologia de broker obrigaria atualizar SDKs em massa
3. **Governança:** gateway centraliza quotas, validações e políticas de tenant

---

## Stack de referência (resumo)

- **Cliente .NET:** `ILogger` + Provider/Sink com `System.Threading.Channels`
- **Transporte:** gRPC + Protobuf (preferência) ou UDP (casos específicos)
- **Ingestão:** Gateway .NET (Kestrel otimizado) + rate limiting + auth
- **Mensageria:** NATS ou RabbitMQ
- **Processamento:** Worker Service .NET (enriquecimento + normalização)
- **Storage:** ClickHouse (principal) ou VictoriaLogs (alternativa)

## Próximas decisões (para detalhar a fase 2)

- Autenticação (API key vs mTLS vs OAuth2 client credentials)
- Estratégia de multi-região e roteamento (latência vs custo)
- Esquema de particionamento no storage (por tenant/tempo/serviço)
- UI/consulta (Dashboards, alertas, exportação)
- Política de PII e compliance (LGPD)

---

## Política de PII e compliance (LGPD)

### Objetivo

Garantir que a plataforma de logs não se torne um repositório de dados pessoais desnecessários e que exista governança clara para coleta, retenção, acesso e expurgo, alinhada à LGPD.

### Regras de negócio

1. **Minimização de dados**
    - Por padrão, **não coletar** PII em logs (nome, e-mail, CPF, endereço, telefone, dados de cartão, etc.).
    - A aplicação cliente deve registrar identificadores técnicos (ex.: `user_id` interno pseudonimizado) em vez de dados pessoais em texto livre.
2. **Classificação de campos**
    - Definir uma taxonomia simples de dados:
        - **Publico/Técnico** (ok para log)
        - **Sensível** (PII/segredos) (bloqueado/mascarado)
    - Todo campo “livre” (ex.: `message`, `exception`, `stacktrace`, `properties`) é potencial vetor de PII.
3. **Mascaramento e redaction**
    - Aplicar redaction em múltiplas camadas (defense in depth):
        - **No SDK**: filtros opcionais para bloquear padrões óbvios (tokens, e-mails, documentos)
        - **No Gateway/Ingestor**: regras centralizadas e atualizáveis sem redeploy do cliente
    - Estratégias:
        - mascarar parcialmente (ex.: `email` → `d***@dominio.com`)
        - substituir por placeholder (`[REDACTED]`)
        - remover campo inteiro quando for sensível
4. **Segredos e credenciais**
    - Bloqueio obrigatório de:
        - tokens (JWT, API keys)
        - headers sensíveis (Authorization, Cookie)
        - credenciais em connection strings
    - Eventos com segredo detectado podem:
        - ser descartados (por política), ou
        - ser aceitos com redaction + sinalização de violação
5. **Retenção e expurgo**
    - Retenção deve ser configurável por tenant/ambiente (ex.: produção 15–30 dias, dev 7 dias).
    - Expurgo automático (TTL) no storage é mandatório.
    - Para solicitações de titulares (LGPD), oferecer mecanismo de:
        - localizar por identificador pseudonimizado quando aplicável
        - expurgar por chave (quando tecnicamente viável e permitido pela modelagem)
6. **Controle de acesso e auditoria**
    - Acesso aos logs deve seguir **least privilege**:
        - permissões por tenant/ambiente/serviço
        - trilha de auditoria (quem consultou, quando, quais filtros)
    - Logs não devem ser exportados livremente sem trilha e justificativa (dependendo do contexto).
7. **Residência e transferência**
    - Definir onde os dados ficam armazenados e as regras para replicação/multi-região.
    - Se houver cópias/replicação, aplicar as mesmas regras de retenção e expurgo.

### Requisitos técnicos mínimos (para suportar as regras)

- Capacidade de redaction por pipeline (gateway/ingestor)
- Campos estruturados para `tenant_id`, `service`, `environment` e identificadores pseudonimizados
- TTL/particionamento por tempo no storage
- Auditoria de queries e exportações