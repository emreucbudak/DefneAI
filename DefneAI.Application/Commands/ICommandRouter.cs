namespace DefneAI.Application.Commands;

public interface ICommandRouter
{
    Task<string> RouteAsync(
        string input,
        CancellationToken cancellationToken = default);
}
