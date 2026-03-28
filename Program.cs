namespace ConnectCLI;

internal static class Program
{
    private static readonly IReadOnlyList<string> DialogueScript =
    [
        "What is your name?",
        "Nice to meet you. My name is Alfantin.",
        "How old are you?",
        "Do you remember my name?"
    ];

    private static async Task<int> Main(string[] args)
    {
        var provider = args.Length > 0 ? args[0].Trim().ToLowerInvariant() : "codex";
        var connector = CreateConnector(provider);

        if (connector is null)
        {
            Console.Error.WriteLine("Unknown provider. Use: codex or claude");
            return 1;
        }

        Console.WriteLine($"Provider: {provider}");
        Console.WriteLine();

        foreach (var prompt in DialogueScript)
        {
            Console.WriteLine($"You: {prompt}");
            var response = await connector.AskAsync(prompt);

            if (string.IsNullOrWhiteSpace(response))
            {
                Console.Error.WriteLine($"{provider}: No response received.");
                return 1;
            }

            Console.WriteLine($"{provider}: {response.Trim()}");
            Console.WriteLine();
        }

        return 0;
    }

    private static CliConnectorBase? CreateConnector(string provider) => provider switch
    {
        "codex" => new CodexConnector(),
        "claude" => new ClaudeConnector(),
        _ => null
    };
}
