# maf-a2a-agent
Exemplo de A2A com o Microsoft Agent Framework.

## Projetos

### A2AServer
API ASP.NET Core que expõe um agente A2A simples (Echo) e seus endpoints.

Principais endpoints:
- `GET /health` retorna status simples.
- `POST /echo` endpoint A2A para enviar mensagens.
- `GET /echo/.well-known/agent.json` (via `MapWellKnownAgentCard`) retorna o Agent Card.

O agente `EchoAgent` responde com `Echo: <mensagem>` para qualquer texto recebido.

### A2AAgent
Console app que consome um agente A2A remoto. Ele lê a URL do agente a partir da variável `A2A_AGENT_HOST`, resolve o Agent Card e executa uma chamada de exemplo.

## Requisitos
- .NET SDK com suporte a `net10.0` (ver `*.csproj`).

## Como rodar

### 1) Subir o servidor
Execute o A2AServer com um perfil HTTP ou HTTPS.

```zsh
# HTTP (porta padrão 5110)
dotnet run --project src/A2AServer --launch-profile http

# HTTPS + HTTP (porta padrão 7260 + 5110)
dotnet run --project src/A2AServer --launch-profile https
```

### 2) Rodar o cliente A2AAgent
Aponte o cliente para o endpoint do agente e execute:

```zsh
export A2A_AGENT_HOST="http://localhost:5110/echo"

# Alternativa HTTPS, se estiver usando o perfil https
# export A2A_AGENT_HOST="https://localhost:7260/echo"

dotnet run --project src/A2AAgent
```

## Dicas rápidas
- Você pode verificar a saúde em `http://localhost:5110/health`.
- O Agent Card fica em `http://localhost:5110/echo/.well-known/agent.json`.
