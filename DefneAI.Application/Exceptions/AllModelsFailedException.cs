namespace DefneAI.Application.Exceptions;

public sealed class AllModelsFailedException(
    IReadOnlyCollection<ModelRequestFailedException> failures)
    : Exception(
        "Hiçbir modelden yanıt alınamadı." +
        string.Concat(failures.Select(
            failure => $"{Environment.NewLine}- {failure.Message}")),
        new AggregateException(failures));
