# Agendador de Tarefas MCP
q-developer-quest-tdc-2025
Um agendador de tarefas simples em .NET que utiliza conceitos do Model Context Protocol (MCP).

## Arquitetura do Sistema

![Arquitetura do Sistema](generated-diagrams/arquitetura_agendador.png)

## Funcionalidades

- ✅ Adicionar tarefas com data/hora agendada
- ✅ Listar todas as tarefas
- ✅ Visualizar tarefas pendentes
- ✅ Marcar tarefas como concluídas
- ✅ Excluir tarefas
- ✅ Persistência em arquivo JSON
- ✅ Prioridades (Low, Medium, High)
- ✅ IDs truncados para facilitar uso

## Como usar

1. **Compilar o projeto:**
   ```bash
   dotnet build
   ```

2. **Executar:**
   ```bash
   dotnet run
   ```

3. **Comandos disponíveis:**
   - `add` - Adicionar nova tarefa
   - `list` - Listar todas as tarefas
   - `pending` - Mostrar tarefas pendentes
   - `complete` - Marcar tarefa como concluída
   - `delete` - Excluir tarefa
   - `quit` - Sair do programa

## Estrutura do Projeto

```
Workshop/
├── Models/
│   └── Task.cs                    # Modelo de dados da tarefa e enum de prioridade
├── McpServer.cs                   # Servidor MCP com lógica de negócio
├── Program.cs                     # Interface CLI e controle de fluxo
├── tasks.json                     # Arquivo de persistência (criado automaticamente)
├── generated-diagrams/
│   └── arquitetura_agendador.png  # Diagrama da arquitetura
├── arquitetura_agendador_drawio.xml # Arquivo para importar no Draw.io
└── README.md                      # Este arquivo

Arquivos do projeto .NET:
├── TaskScheduler.csproj           # Configuração do projeto
└── bin/                           # Executáveis compilados
└── obj/                           # Arquivos temporários de compilação
```

## Componentes da Arquitetura

### 1. Interface de Usuário (`Program.cs`)
- CLI interativa com menu de comandos
- Validação de entrada do usuário
- Formatação de saída com emojis e cores

### 2. Lógica de Negócio (`McpServer.cs`)
- Gerenciamento de tarefas (CRUD)
- Persistência em JSON
- Busca por ID truncado (8 caracteres)

### 3. Modelo de Dados (`Models/Task.cs`)
- Classe `Task` com propriedades:
  - `Id` (GUID)
  - `Name` (string)
  - `Description` (string)
  - `ScheduledTime` (DateTime)
  - `IsCompleted` (bool)
  - `Priority` (TaskPriority enum)
- Enum `TaskPriority`: Low, Medium, High

### 4. Persistência (`tasks.json`)
- Serialização/deserialização automática
- Backup de dados entre execuções

## Exemplo de Uso

```
=== Agendador de Tarefas MCP ===

Comandos disponíveis:
1. add - Adicionar tarefa
2. list - Listar tarefas
3. pending - Tarefas pendentes
4. complete - Marcar como concluída
5. delete - Excluir tarefa
6. quit - Sair

Digite o comando: add
Nome da tarefa: Reunião com cliente
Descrição: Apresentar proposta do projeto
Data e hora (dd/MM/yyyy HH:mm): 20/09/2025 14:30
Prioridade (Low/Medium/High): High
Tarefa 'Reunião com cliente' agendada para 20/09/2025 14:30

Digite o comando: list
--- TODAS AS TAREFAS ---
⏰ [a1b2c3d4] Reunião com cliente
   📅 20/09/2025 14:30 | 🔴 Alta
   📝 Apresentar proposta do projeto

Digite o comando: delete
Digite o ID da tarefa para excluir: a1b2c3d4
🗑️ Tarefa 'Reunião com cliente' excluída com sucesso.
```

## Recursos Técnicos

- **Linguagem**: C# (.NET)
- **Persistência**: JSON (System.Text.Json)
- **Interface**: CLI interativa
- **Identificação**: GUID com exibição truncada (8 caracteres)
- **Busca**: Por ID parcial usando `StartsWith()`

## Estimativa de Custos

### Execução Local
- **Custo**: $0.00
- **Recursos**: CPU e memória local
- **Armazenamento**: Arquivo JSON local (~1KB por 100 tarefas)

### Cenários de Deploy (Opcional)

#### 1. AWS Lambda + DynamoDB
- **Lambda**: ~$0.20/mês (1M execuções)
- **DynamoDB**: ~$1.25/mês (25 RCU/WCU)
- **Total estimado**: ~$1.45/mês

#### 2. Container (AWS ECS Fargate)
- **Fargate**: ~$14.40/mês (0.25 vCPU, 0.5GB RAM)
- **Application Load Balancer**: ~$16.20/mês
- **Total estimado**: ~$30.60/mês

#### 3. VM Simples (AWS EC2 t3.micro)
- **EC2**: ~$8.50/mês
- **EBS**: ~$0.80/mês (8GB)
- **Total estimado**: ~$9.30/mês

*Valores baseados na região us-east-1. Para estimativas precisas, use a [Calculadora de Preços AWS](https://calculator.aws).*

## Arquivos de Configuração

- `TaskScheduler.csproj` - Configuração do projeto .NET
- `arquitetura_agendador_drawio.xml` - Diagrama editável para Draw.io
