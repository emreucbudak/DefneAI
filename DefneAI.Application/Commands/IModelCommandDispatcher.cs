using DefneAI.Application.DTOs;

namespace DefneAI.Application.Commands;

public interface IModelCommandDispatcher
{
    Task<string> DispatchAsync(
        string command,
        string parameter,
        CancellationToken cancellationToken = default);

    Task<string> AddModelAsync(
        AddModelDto modelDto,
        CancellationToken cancellationToken = default);
}
