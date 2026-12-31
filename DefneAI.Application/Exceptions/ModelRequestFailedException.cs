namespace DefneAI.Application.Exceptions;

public sealed class ModelRequestFailedException(
    string modelName,
    string reason,
    Exception? innerException = null)
    : Exception($"{modelName}: {reason}", innerException);
