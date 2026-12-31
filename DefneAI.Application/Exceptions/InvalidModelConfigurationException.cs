namespace DefneAI.Application.Exceptions;

public sealed class InvalidModelConfigurationException(
    string serviceId,
    string reason)
    : Exception($"{serviceId} modelinin ayarları geçersiz: {reason}");
