using DefneAI.Application.Commands;
using DefneAI.Application.Router;

namespace DefneAI.Infrastructure.Commands;

public sealed class CommandRouter(
    IConsoleCommandDispatcher consoleDispatcher,
    IModelCommandDispatcher modelDispatcher,
    IChatCommandDispatcher chatDispatcher,
    DefneAgentRouter promptRouter) : ICommandRouter
{
    private static readonly Dictionary<string, string> CommandRoutes = new()
    {
        ["komutlar"] = "console",
        ["nasilkullanilir"] = "console",
        ["neyapar"] = "console",
        ["modelekle"] = "model",
        ["modellistele"] = "model",
        ["modelguncelle"] = "model",
        ["modelsil"] = "model",
        ["yenichat"] = "chat",
        ["sohbetler"] = "chat",
        ["chatsec"] = "chat",
        ["chatsil"] = "chat",
    };

    public async Task<string> RouteAsync(
        string input,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input);

        string text = input.Trim();
        if (!text.StartsWith('/'))
        {
            return await promptRouter.GetPromptResult(input, cancellationToken);
        }

        string[] parts = text[1..].Split(' ', 2, StringSplitOptions.TrimEntries);
        string command = parts[0].ToLowerInvariant();
        string parameter = parts.Length > 1 ? parts[1] : string.Empty;

        if (!CommandRoutes.TryGetValue(command, out string? route))
        {
            return "Geçersiz komut. Komutları görmek için /komutlar yazın.";
        }

        return route switch
        {
            "console" => consoleDispatcher.Dispatch(command, parameter),
            "model" => await modelDispatcher.DispatchAsync(command, parameter, cancellationToken),
            "chat" => await chatDispatcher.DispatchAsync(command, parameter, cancellationToken),
            _ => throw new InvalidOperationException($"Tanımsız komut yolu: {route}")
        };
    }
}
