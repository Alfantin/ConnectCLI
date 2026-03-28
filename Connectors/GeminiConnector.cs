using System.Collections.Generic;

namespace ConnectCLI;

internal sealed class GeminiConnector : CliConnectorBase
{
    protected override (string fileName, IReadOnlyList<string> arguments) BuildCommand(string prompt)
        => ("gemini", ["-p", prompt]);
}

