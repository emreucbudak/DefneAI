namespace DefneAI.Application.Exceptions;

public sealed class UnsupportedModelPurposeException(string modelPurpose)
    : Exception(
        $"Desteklenmeyen model amacı: {modelPurpose}. " +
        "Desteklenenler: coding, office, websearch, chat.");
