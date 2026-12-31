using DefneAI.Domain.Enums;

namespace DefneAI.Application.Exceptions;

public sealed class ModelNotFoundForPurposeException(AITaskType purpose)
    : Exception(
        $"Bu istek için {GetPurposeName(purpose)} amaçlı model yok. " +
        "Eklemek için /modelekle yazın.")
{
    private static string GetPurposeName(AITaskType purpose)
    {
        return purpose switch
        {
            AITaskType.Coding => "coding",
            AITaskType.OfficeTask => "office",
            AITaskType.WebSearch => "websearch",
            AITaskType.GeneralChat => "chat",
            _ => purpose.ToString()
        };
    }
}
