namespace ConnectCLI;

internal static class Program
{
    private static readonly IReadOnlyList<string> DialogueScript =
    [
        "Adın ne?",
        "Memnun oldum.",
        "Kaç yaşındasın?"
    ];

    private static async Task<int> Main(string[] args)
    {

        var connector = new ClaudeConnector();
        var provider = connector.GetType().Name;

        Console.WriteLine($"Sağlayıcı: {nameof(ClaudeConnector)}");
        Console.WriteLine();

        foreach (var prompt in DialogueScript)
        {
            Console.WriteLine($"Sen: {prompt}");
            var response = await connector.AskAsync(prompt);

            if (string.IsNullOrWhiteSpace(response))
            {
                Console.Error.WriteLine($"{provider}: Yanıt alınamadı.");
                return 1;
            }

            Console.WriteLine($"{provider}: {response.Trim()}");
            Console.WriteLine();
        }

        return 0;
    }

}