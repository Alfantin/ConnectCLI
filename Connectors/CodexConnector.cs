using System;
using System.Collections.Generic;
using System.Text.Json;

namespace ConnectCLI;

internal sealed class CodexConnector : CliConnectorBase
{
    protected override (string fileName, IReadOnlyList<string> arguments) BuildCommand(string prompt)
        => ("codex", ["exec", "--skip-git-repo-check", "--json", prompt]);

    protected override string ParseResponse(int exitCode, string stdout, string stderr)
    {
        var reply = ExtractCodexAgentMessage(stdout);
        if (!string.IsNullOrWhiteSpace(reply))
        {
            return reply;
        }

        if (!string.IsNullOrWhiteSpace(stderr))
        {
            return stderr;
        }

        return exitCode == 0 ? string.Empty : "Codex CLI çıktı üretmeden başarısız oldu.";
    }

    private static string ExtractCodexAgentMessage(string jsonl)
    {
        string lastMessage = string.Empty;
        var lines = jsonl.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            try
            {
                using var doc = JsonDocument.Parse(line);
                var root = doc.RootElement;

                if (!root.TryGetProperty("type", out var typeProp) ||
                    !string.Equals(typeProp.GetString(), "item.completed", StringComparison.Ordinal))
                {
                    continue;
                }

                if (!root.TryGetProperty("item", out var itemProp) ||
                    !itemProp.TryGetProperty("type", out var itemTypeProp) ||
                    !string.Equals(itemTypeProp.GetString(), "agent_message", StringComparison.Ordinal))
                {
                    continue;
                }

                if (itemProp.TryGetProperty("text", out var textProp))
                {
                    lastMessage = textProp.GetString() ?? string.Empty;
                }
            }
            catch (JsonException)
            {
                // JSON olmayan satırları yok say.
            }
        }

        return lastMessage.Trim();
    }
}

