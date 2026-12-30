using System.Text;
using DefneAI.Application.Commands;
using DefneAI.Application.DTOs;
using DefneAI.Application.Execution;
using DefneAI.Application.PromptAnalysis;
using DefneAI.Application.ChatSession;
using DefneAI.Application.InitializerService;
using DefneAI.Application.ChatClientFactory;
using DefneAI.Application.ModelFactory;
using DefneAI.Application.Repository;
using DefneAI.Application.Router;
using DefneAI.Application.PromptStates;
using DefneAI.Application.Validators;
using DefneAI.Commands;
using DefneAI.ConsoleUI.PromptStates;
using DefneAI.Infrastructure.ChatSession;
using DefneAI.Infrastructure.Commands;
using DefneAI.Infrastructure.ExecutionService;
using DefneAI.Infrastructure.InitializerService;
using DefneAI.Infrastructure.ChatClientFactory;
using DefneAI.Infrastructure.ModelFactory;
using DefneAI.Infrastructure.Tools;
using DefneAI.Persistence.Db;
using DefneAI.Persistence.Repository;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

Console.Title = "DefneAI - The AI Assistant for Developers";
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;
if (!Console.IsOutputRedirected)
{
    Console.BackgroundColor = ConsoleColor.Black;
    Console.Clear();
}

AnsiConsole.WriteLine();
AnsiConsole.Write(
    new FigletText("DEFNE AI")
    {
        Color = Color.DeepSkyBlue1,
        Justification = Justify.Center,
    });
AnsiConsole.WriteLine();
AnsiConsole.Write(new Markup("[bold]DefneAI'a hoş geldiniz![/]").Centered());
AnsiConsole.Write(new Markup("[grey]DefneAI, kod yazmanıza ve hataları çözmenize yardımcı olan bir yapay zekâ asistanıdır.[/]").Centered());
AnsiConsole.Write(new Markup("[dim]Tüm komutları ve açıklamalarını görmek için /komutlar yazabilirsiniz.[/]").Centered());
AnsiConsole.WriteLine();
AnsiConsole.WriteLine();

/*
DefneAI is an AI assistant designed to help developers with various tasks. It can automate application management, provide code suggestions, and assist in debugging. The assistant leverages the power of AI to enhance productivity and streamline development workflows.
*/
ServiceCollection services = new();
services.AddMemoryCache();
services.AddSingleton<IConsoleCommandDispatcher, ConsoleCommandDispatcher>();
services.AddScoped<IModelCommandDispatcher, ModelCommandDispatcher>();
services.AddScoped<IChatCommandDispatcher, ChatCommandDispatcher>();
services.AddScoped<ICommandRouter, CommandRouter>();
services.AddSingleton<ApplicationTools>();
services.AddSingleton<CommandTools>();
services.AddSingleton<FileTools>();
services.AddSingleton<ModelTools>();
services.AddSingleton<WebTools>();
services.AddSingleton<IChatClientFactory, DynamicChatClientFactory>();
services.AddSingleton<IValidator<AddModelDto>, AddModelDtoValidator>();
services.AddSingleton<IModelProviderFactory, ModelProviderFactory>();
services.AddScoped<IModelRepository, ModelRepository>();
services.AddScoped<IChatRepository, ChatRepository>();
services.AddScoped<IPromptRepository, PromptRepository>();
services.AddScoped<IAIResponseRepository, AIResponseRepository>();
services.AddSingleton<IChatSessionService, ChatSessionService>();
services.AddScoped<IModelInitializerService, ModelInitializerService>();
services.AddScoped<IPromptAnalysisService, PromptAnalysisService>();
services.AddScoped<IExecutionService, ExecutionService>();
services.AddScoped<IContext, PromptStateContext>();
services.AddScoped<DefneAgentRouter>();
string? databaseConnection =
    Environment.GetEnvironmentVariable("DEFNEAI_DB_CONNECTION") ??
    Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
bool isDatabaseConfigured = !string.IsNullOrWhiteSpace(databaseConnection);
services.AddDbContext<ModelDbContext>(options =>
{
    if (isDatabaseConfigured)
    {
        options.UseNpgsql(databaseConnection);
    }
});

using ServiceProvider serviceProvider = services.BuildServiceProvider();
using IServiceScope scope = serviceProvider.CreateScope();

IModelInitializerService modelInitializer = scope.ServiceProvider.GetRequiredService<IModelInitializerService>();
ICommandRouter router = scope.ServiceProvider.GetRequiredService<ICommandRouter>();

if (isDatabaseConfigured)
{
    Console.WriteLine(await modelInitializer.InitializeModelAsync());
}
else
{
    Console.WriteLine(
        "Model veritabani yapilandirilmadi. " +
        "Model komutlari ve AI calistirmak icin DEFNEAI_DB_CONNECTION ayarla.");
}

while (true)
{
    AnsiConsole.Write(new Rule());
    AnsiConsole.WriteLine();
    AnsiConsole.Write(new Rule());
    AnsiConsole.Cursor.MoveUp(2);

    string? userInput = Console.ReadLine();
    AnsiConsole.Cursor.MoveUp(3);

    if (userInput is null)
    {
        break;
    }

    if (string.IsNullOrWhiteSpace(userInput))
    {
        continue;
    }

    string response = await router.RouteAsync(userInput);
    AnsiConsole.Markup("[bold green]Defne:[/] ");
    AnsiConsole.WriteLine(response);
    AnsiConsole.WriteLine();
}
