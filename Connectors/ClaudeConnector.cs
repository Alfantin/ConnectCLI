using System.Collections.Generic;

namespace ConnectCLI;

internal sealed class ClaudeConnector : CliConnectorBase
{
    protected override (string fileName, IReadOnlyList<string> arguments) BuildCommand(string prompt)
        => ("claude", ["-p", prompt]);
}

