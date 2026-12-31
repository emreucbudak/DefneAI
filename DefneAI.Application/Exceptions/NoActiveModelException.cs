namespace DefneAI.Application.Exceptions;

public sealed class NoActiveModelException()
    : Exception("Kayıtlı model yok. Eklemek için /modelekle yazın.");
