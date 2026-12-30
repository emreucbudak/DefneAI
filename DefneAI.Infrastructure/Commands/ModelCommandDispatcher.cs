using System.Globalization;
using DefneAI.Application.Commands;
using DefneAI.Application.DTOs;
using DefneAI.Application.ModelFactory;
using DefneAI.Application.Repository;
using DefneAI.Domain.Models;

namespace DefneAI.Infrastructure.Commands;

public sealed class ModelCommandDispatcher(
    IModelRepository repository,
    IModelProviderFactory modelProviderFactory) : IModelCommandDispatcher
{
    public async Task<string> DispatchAsync(
        string command,
        string parameter,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            return command switch
            {
                "modelekle" => await AddModel(parameter, cancellationToken),
                "modellistele" => await ListModels(),
                "modelguncelle" => await UpdateModel(parameter),
                "modelsil" => await RemoveModel(parameter),
                _ => throw new ArgumentException("Geçersiz komut.", nameof(command))
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return $"Komut çalıştırılamadı: {ex.Message}";
        }
    }

    public async Task<string> AddModelAsync(
        AddModelDto modelDto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(modelDto);
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            return await SaveModelAsync(modelDto);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return $"Model eklenemedi: {ex.Message}";
        }
    }

    private async Task<string> AddModel(
        string arguments,
        CancellationToken cancellationToken)
    {
        string[] addArguments = arguments.Split(
            ' ',
            7,
            StringSplitOptions.RemoveEmptyEntries);

        if (addArguments.Length != 7)
        {
            return "Kullanım: /modelekle {modelAdı} {sağlayıcı} {apiKey} " +
                "{amaç} {temperature} {priority} {açıklama}";
        }

        if (!double.TryParse(
                addArguments[4],
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double temperature))
        {
            return "Temperature geçerli bir sayı olmalıdır.";
        }

        if (!int.TryParse(
                addArguments[5],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out int priorityNumber))
        {
            return "Priority geçerli bir tam sayı olmalıdır.";
        }

        return await AddModelAsync(
            new AddModelDto(
                ModelName: addArguments[0],
                Provider: addArguments[1],
                ApiKey: addArguments[2],
                ModelPurpose: addArguments[3],
                ModelDescription: addArguments[6],
                Temperature: temperature,
                PriorityNumber: priorityNumber),
            cancellationToken);
    }

    private async Task<string> SaveModelAsync(AddModelDto modelDto)
    {
        AIModelProvider model = modelProviderFactory.Create(modelDto);
        return await repository.AddModel(model);
    }

    private async Task<string> ListModels()
    {
        AIModelProvider[] models = (await repository.GetAllModelProviders())
            .Where(model => !model.IsRemoved)
            .OrderBy(model => model.PriorityNumber)
            .ThenBy(model => model.Id)
            .ToArray();

        if (models.Length == 0)
        {
            return "Kayıtlı model bulunamadı.";
        }

        return string.Join(Environment.NewLine, models.Select(model =>
            $"{model.Id} | {model.ModelName} | {model.ModelId} | {model.ServiceId} | " +
            $"Öncelik: {model.PriorityNumber}"));
    }

    private async Task<string> UpdateModel(string arguments)
    {
        string[] updateArguments = arguments.Split(
            ' ',
            3,
            StringSplitOptions.RemoveEmptyEntries);

        return updateArguments.Length < 3
            ? "Kullanım: /modelguncelle {modelAdı} {argümanAdı} {argümanDeğeri}"
            : await repository.UpdateModel(
                updateArguments[0],
                updateArguments[1],
                updateArguments[2]);
    }

    private async Task<string> RemoveModel(string arguments)
    {
        return string.IsNullOrWhiteSpace(arguments)
            ? "Kullanım: /modelsil {modelAdı}"
            : await repository.RemoveModel(arguments.Trim());
    }
}
