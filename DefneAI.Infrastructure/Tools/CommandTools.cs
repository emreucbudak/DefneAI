using System.ComponentModel;
using System.Diagnostics;
using DefneAI.Application.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace DefneAI.Infrastructure.Tools;

public sealed class CommandTools(IServiceScopeFactory scopeFactory)
{
    [Description("DefneAI komutunu CommandRouter üzerinden çalıştırır")]
    public Task<string> ExecuteCommand(string command)
    {
        if (string.IsNullOrWhiteSpace(command) || !command.TrimStart().StartsWith('/'))
        {
            return Task.FromResult("Geçersiz komut. Komutlar / ile başlamalıdır.");
        }

        return RouteCommandAsync(command);
    }

    [Description("Bu Fonksiyon istenen komudu PowerShell'de çalıştırır")]
    public string ExecutePowerShellCommand(string command)
    {
        try
        {
            var process = new Process();
            process.StartInfo.FileName = "powershell.exe";
            process.StartInfo.Arguments = $"-Command \"{command}\"";
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            return $"PowerShell komutu başarıyla çalıştırıldı. Çıktı:\n{output}";
        }
        catch (Exception ex)
        {
            return $"PowerShell komutu çalıştırılamadı: {ex.Message}";
        }
    }

    private async Task<string> RouteCommandAsync(
        string command,
        CancellationToken cancellationToken = default)
    {
        using IServiceScope scope = scopeFactory.CreateScope();
        ICommandRouter commandRouter =
            scope.ServiceProvider.GetRequiredService<ICommandRouter>();

        return await commandRouter.RouteAsync(
            command,
            cancellationToken);
    }
}
