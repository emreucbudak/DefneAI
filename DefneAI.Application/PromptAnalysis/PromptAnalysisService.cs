using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DefneAI.Application.InitializerService;
using DefneAI.Application.Repository;
using DefneAI.Domain.Enums;
using DefneAI.Domain.Models;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel.Agents;

namespace DefneAI.Application.PromptAnalysis;

public sealed class PromptAnalysisService(
    IModelInitializerService modelInitializerService,
    IPromptRepository promptRepository) : IPromptAnalysisService
{
    private static readonly JsonSerializerOptions AnalysisJsonOptions = new()
    {
        Converters =
        {
            new JsonStringEnumConverter(allowIntegerValues: false)
        }
    };

    public async Task AnalyzeAsync(
        Prompt prompt,
        ChatHistoryAgentThread chatHistoryThread,
        CancellationToken cancellationToken = default,
        bool persistChanges = true)
    {
        ArgumentNullException.ThrowIfNull(prompt);
        ArgumentNullException.ThrowIfNull(chatHistoryThread);
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt.Content);
        cancellationToken.ThrowIfCancellationRequested();

        string analysisPrompt = $$"""
            Analyze the user's request once and return its routing classification.
            Return exactly one JSON object. Do not return markdown or an explanation.

            Allowed intent values:
            - Coding: software development, architecture, debugging, code, model or tool configuration.
            - OfficeTask: documents, spreadsheets, presentations, email or calendar work.
            - WebSearch: information that requires browsing, current data or online research.
            - GeneralChat: conversation, chat-session management, explanation or other requests.

            Use this exact JSON shape:
            {
              "intent": "Coding"
            }

            User request:
            {{prompt.Content}}
            """;

        List<ChatMessage> messages = chatHistoryThread.ChatHistory
            .Select(message => new ChatMessage(
                new ChatRole(message.Role.Label),
                message.Content))
            .ToList();
        messages.Add(new ChatMessage(ChatRole.User, analysisPrompt));

        IList<HarnessAgent> agents =
            await modelInitializerService.GetPromptAnalysisAgentsAsync();
        if (agents.Count == 0)
        {
            throw new InvalidOperationException(
                "Prompt analysis requires at least one active AI model.");
        }

        List<Exception> failures = new(agents.Count);
        AITaskType? intent = null;

        foreach (HarnessAgent agent in agents)
        {
            StringBuilder responseBuilder = new();

            try
            {
                await foreach (AgentResponseUpdate response in agent.RunStreamingAsync(
                    messages,
                    session: null,
                    cancellationToken: cancellationToken))
                {
                    responseBuilder.Append(response.Text);
                }

                intent = ParseModelResponse(responseBuilder.ToString());
                break;
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                failures.Add(new InvalidOperationException(
                    $"{agent.Id ?? agent.Name ?? "Unknown"} could not analyze the prompt.",
                    exception));
            }
        }

        if (intent is null)
        {
            throw new AggregateException(
                "None of the active AI models could analyze the prompt.",
                failures);
        }

        prompt.ApplyAnalysis(intent.Value);

        if (persistChanges)
        {
            await promptRepository.SaveAsync(prompt, cancellationToken);
        }
    }

    private static AITaskType ParseModelResponse(string modelResponse)
    {
        if (string.IsNullOrWhiteSpace(modelResponse))
        {
            throw new InvalidOperationException(
                "Prompt analysis model returned an empty response.");
        }

        int jsonStart = modelResponse.IndexOf('{');
        int jsonEnd = modelResponse.LastIndexOf('}');
        if (jsonStart < 0 || jsonEnd <= jsonStart)
        {
            throw new InvalidOperationException(
                $"Prompt analysis model returned invalid JSON: '{modelResponse.Trim()}'.");
        }

        try
        {
            using JsonDocument document = JsonDocument.Parse(
                modelResponse[jsonStart..(jsonEnd + 1)]);
            JsonElement root = document.RootElement;

            return root.GetProperty("intent")
                .Deserialize<AITaskType>(AnalysisJsonOptions);
        }
        catch (Exception exception) when (
            exception is JsonException or
            KeyNotFoundException or
            InvalidOperationException)
        {
            throw new InvalidOperationException(
                $"Prompt analysis model returned invalid analysis JSON: '{modelResponse.Trim()}'.",
                exception);
        }
    }
}
