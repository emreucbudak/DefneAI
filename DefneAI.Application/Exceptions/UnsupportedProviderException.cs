namespace DefneAI.Application.Exceptions;

public sealed class UnsupportedProviderException(string provider)
    : Exception(
        $"Desteklenmeyen sağlayıcı: {provider}. " +
        "Desteklenenler: ollama, lmstudio, openai, openrouter, groq, deepseek, gemini.");
