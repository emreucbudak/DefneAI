using DefneAI.Application.ChatClientFactory;
using DefneAI.Application.InitializerService;
using DefneAI.Application.Repository;
using DefneAI.Domain.Enums;
using DefneAI.Domain.Models;
using DefneAI.Infrastructure.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace DefneAI.Infrastructure.InitializerService;

public sealed class ModelInitializerService(
    IModelRepository repo,
    IChatClientFactory chatClientFactory,
    ApplicationTools applicationTools,
    CommandTools commandTools,
    FileTools fileTools,
    ModelTools modelTools,
    WebTools webTools) : IModelInitializerService
{
    public async Task<string> InitializeModelAsync()
    {
        try
        {
            AIModelProvider[] models = await GetActiveModelsAsync();
            chatClientFactory.CreateChatClients(models);
            return $"{models.Length} model çalışmaya hazır.";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public async Task<IList<HarnessAgent>> GetPromptAnalysisAgentsAsync()
    {
        AIModelProvider[] models = await GetActiveModelsAsync();
        return CreateHarnessAgents(
            models,
            allowWebSearch: false,
            enableTools: false);
    }

    public async Task<IList<HarnessAgent>> GetHarnessAgentsAsync(
        AITaskType taskType,
        bool enableTools)
    {
        AIModelProvider[] models = await GetActiveModelsAsync();
        AIModelProvider[] matchingModels = models
            .Where(model => model.ModelPurpose == taskType)
            .ToArray();
        return CreateHarnessAgents(
            matchingModels,
            allowWebSearch: true,
            enableTools);
    }

    private IList<HarnessAgent> CreateHarnessAgents(
        IReadOnlyCollection<AIModelProvider> models,
        bool allowWebSearch,
        bool enableTools)
    {
        IReadOnlyDictionary<string, IChatClient> chatClients =
            chatClientFactory.GetCachedChatClients() ??
            chatClientFactory.CreateChatClients(models);
        List<HarnessAgent> modelAgents = new(models.Count);

        foreach (AIModelProvider model in models)
        {
            if (!chatClients.TryGetValue(model.ServiceId, out IChatClient? chatClient))
            {
                throw new InvalidOperationException(
                    $"{model.ServiceId} için IChatClient bulunamadı.");
            }

            bool enableWebSearch =
                allowWebSearch &&
                model.ProviderType == AIProviderType.Gemini &&
                model.ModelPurpose == AITaskType.WebSearch;
            HarnessAgent modelAgent = new(
                chatClient,
                new HarnessAgentOptions
                {
                    Id = model.ServiceId,
                    Name = model.ModelName,
                    Description = model.ModelDescription,
                    HarnessInstructions = string.IsNullOrWhiteSpace(model.ModelSystemPrompt)
                        ? HarnessAgent.DefaultInstructions
                        : model.ModelSystemPrompt,
                    ChatOptions = new ChatOptions
                    {
                        Instructions = model.ModelInstructions,
                        Temperature = (float)model.Temperature,
                        Tools = enableTools ? CreateTools() : []
                    },
                    DisableWebSearch = !enableWebSearch
                });

            modelAgents.Add(modelAgent);
        }

        return modelAgents;
    }

    private IList<AITool> CreateTools()
    {
        // ModelTools.AddModel bağlanmaz; API anahtarı modele gönderilmemelidir.
        return
        [
            AIFunctionFactory.Create(applicationTools.OpenApplication),
            AIFunctionFactory.Create(applicationTools.CloseApplication),
            AIFunctionFactory.Create(applicationTools.CheckApplicationStatus),
            AIFunctionFactory.Create(commandTools.ExecuteCommand),
            AIFunctionFactory.Create(commandTools.ExecutePowerShellCommand),
            AIFunctionFactory.Create(fileTools.OpenFileOrLink),
            AIFunctionFactory.Create(fileTools.ReadFileContent),
            AIFunctionFactory.Create(fileTools.ModifyFileContent),
            AIFunctionFactory.Create(fileTools.DeleteFile),
            AIFunctionFactory.Create(modelTools.ListModels),
            AIFunctionFactory.Create(modelTools.UpdateModel),
            AIFunctionFactory.Create(modelTools.RemoveModel),
            AIFunctionFactory.Create(webTools.OpenWebLink),
            AIFunctionFactory.Create(webTools.SearchYouTubeVideos),
            AIFunctionFactory.Create(webTools.OpenYouTubeVideo),
            AIFunctionFactory.Create(webTools.OpenGmailAndFetchEmails)
        ];
    }

    private async Task<AIModelProvider[]> GetActiveModelsAsync()
    {
        IEnumerable<AIModelProvider> models = await repo.GetAllModelProviders();
        return models
            .Where(model => !model.IsRemoved)
            .OrderBy(model => model.PriorityNumber)
            .ThenBy(model => model.Id)
            .ToArray();
    }
}
