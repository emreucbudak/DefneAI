namespace DefneAI.Application.Commands;

public interface IChatCommandDispatcher
{
    Task<string> DispatchAsync(
        string command,
        string parameter,
        CancellationToken cancellationToken = default);
}
