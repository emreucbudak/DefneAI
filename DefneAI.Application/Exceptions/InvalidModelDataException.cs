namespace DefneAI.Application.Exceptions;

public sealed class InvalidModelDataException(IEnumerable<string> errors)
    : Exception(string.Join(" ", errors));
