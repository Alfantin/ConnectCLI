using System.Text.Json;

namespace ConnectCLI;

internal sealed class CodexConnector : CliConnectorBase
{
    private string? _threadId;

    protected override (string fileName, IReadOnlyList<string> arguments) BuildCommand(string prompt)
    {
        var baseArgs = new List<string>
        {
            "--disable", "plugins",
            "--disable", "shell_snapshot",
            "exec"
        };

        if (!string.IsNullOrWhiteSpace(_threadId))
        {
            baseArgs.Add("resume");
            baseArgs.Add("--skip-git-repo-check");
            baseArgs.Add("--json");
            baseArgs.Add(_threadId);
            baseArgs.Add(prompt);
            return ("codex", baseArgs);
        }

        baseArgs.Add("--skip-git-repo-check");
        baseArgs.Add("--json");
        baseArgs.Add(prompt);
        return ("codex", baseArgs);
    }

    protected override string ParseResponse(int exitCode, string stdout, string stderr)
    {
        CaptureThreadId(stdout);

        var reply = ExtractAgentMessage(stdout);
        if (!string.IsNullOrWhiteSpace(reply))
        {
            return reply;
        }

        return base.ParseResponse(exitCode, stdout, stderr);
    }

    private void CaptureThreadId(string jsonl)
    {
        if (!string.IsNullOrWhiteSpace(_threadId))
        {
            return;
        }

        foreach (var line in GetLines(jsonl))
        {
            try
            {
                using var doc = JsonDocument.Parse(line);
                var root = doc.RootElement;

                if (root.TryGetProperty("thread_id", out var threadIdProp))
                {
                    var value = threadIdProp.GetString();
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        _threadId = value;
                        return;
                    }
                }
            }
            catch (JsonException)
            {
            }
        }
    }

    private static string ExtractAgentMessage(string jsonl)
    {
        var lastMessage = string.Empty;

        foreach (var line in GetLines(jsonl))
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
            }
        }

        return lastMessage.Trim();
    }

    private static IEnumerable<string> GetLines(string content)
        => content.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
}
