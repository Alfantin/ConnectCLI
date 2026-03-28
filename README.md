# ConnectCLI

A minimal .NET console sample that shows how to call AI provider CLIs through a small, standard connector layer.

## Purpose

This project demonstrates one simple pattern:
- define a shared `CliConnectorBase`
- implement provider-specific connectors (`CodexConnector`, `ClaudeConnector`)
- run a short multi-turn dialog from `Program.cs`

It is intentionally small and easy to read, so you can use it as a starting point for your own LLM CLI integrations.

## Providers in this sample

- `codex`
- `claude`

## How it works

1. `Program.cs` chooses a provider (`codex` by default, or via CLI argument).
2. It sends a small scripted dialog.
3. Each connector builds the provider command and parses the response.

## Run

```bash
dotnet run
```

Use a specific provider:

```bash
dotnet run -- codex
dotnet run -- claude
```

## Project structure

- `Program.cs`: app entry point and dialog flow
- `Connectors/CliConnectorBase.cs`: shared process execution logic
- `Connectors/CodexConnector.cs`: Codex command + response parsing
- `Connectors/ClaudeConnector.cs`: Claude command
