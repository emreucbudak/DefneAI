namespace DefneAI.Application.Exceptions;

public sealed class InvalidAnalysisResponseException(
    string modelResponse,
    Exception? innerException = null)
    : Exception(
        string.IsNullOrWhiteSpace(modelResponse)
            ? "Model boş bir analiz yanıtı verdi."
            : $"Model geçersiz bir analiz yanıtı verdi: '{modelResponse.Trim()}'",
        innerException);
