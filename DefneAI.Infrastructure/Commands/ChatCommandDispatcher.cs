using System.Globalization;
using DefneAI.Application.ChatSession;
using DefneAI.Application.Commands;
using DefneAI.Domain.Models;

namespace DefneAI.Infrastructure.Commands;

public sealed class ChatCommandDispatcher(
    IChatSessionService chatSessionService) : IChatCommandDispatcher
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
                "yenichat" => await CreateNewChat(parameter, cancellationToken),
                "sohbetler" => await ListChats(cancellationToken),
                "chatsec" => await SelectChat(parameter, cancellationToken),
                "chatsil" => await DeleteChat(parameter, cancellationToken),
                _ => throw new ArgumentException("Geçersiz komut.", nameof(command))
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return $"Komut çalıştırılamadı: {ex.Message}";
        }
    }

    private async Task<string> CreateNewChat(
        string arguments,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(arguments))
        {
            return "Kullanım: /yenichat";
        }

        Chat chat = await chatSessionService.CreateNewChatAsync(cancellationToken);
        return $"Yeni chat oluşturuldu. Aktif chat: {chat.Id}";
    }

    private async Task<string> ListChats(CancellationToken cancellationToken)
    {
        IReadOnlyList<Chat> chats =
            await chatSessionService.GetChatsAsync(cancellationToken);
        if (chats.Count == 0)
        {
            return "Kayıtlı sohbet bulunamadı.";
        }

        return string.Join(
            Environment.NewLine,
            chats.Select(chat =>
            {
                string activeMarker =
                    chat.Id == chatSessionService.ActiveChatId ? "*" : " ";
                string preview = GetChatPreview(chat);
                string localDate = chat.CreatedAtUtc
                    .ToLocalTime()
                    .ToString("dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture);
                string age = GetRelativeAge(chat.CreatedAtUtc);

                return $"{activeMarker} {chat.Id} | {localDate} ({age}) | " +
                    $"{chat.Prompts.Count} prompt, {chat.Responses.Count} cevap | " +
                    preview;
            }));
    }

    private async Task<string> SelectChat(
        string arguments,
        CancellationToken cancellationToken)
    {
        if (!TryParseChatId(arguments, out int chatId))
        {
            return "Kullanım: /chatsec {chatId}";
        }

        bool selected = await chatSessionService.SelectChatAsync(
            chatId,
            cancellationToken);
        return selected
            ? $"Chat {chatId} aktif hale getirildi."
            : $"Chat {chatId} bulunamadı.";
    }

    private async Task<string> DeleteChat(
        string arguments,
        CancellationToken cancellationToken)
    {
        int chatId;
        if (string.IsNullOrWhiteSpace(arguments))
        {
            Chat activeChat =
                await chatSessionService.GetOrCreateActiveChatAsync(cancellationToken);
            chatId = activeChat.Id;
        }
        else if (!TryParseChatId(arguments, out chatId))
        {
            return "Kullanım: /chatsil [chatId]";
        }

        bool deleted = await chatSessionService.DeleteChatAsync(
            chatId,
            cancellationToken);
        return deleted
            ? $"Chat {chatId} silindi. Aktif chat: {chatSessionService.ActiveChatId}"
            : $"Chat {chatId} bulunamadı.";
    }

    private static bool TryParseChatId(string value, out int chatId)
    {
        return int.TryParse(
                value.Trim(),
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out chatId) &&
            chatId > 0;
    }

    private static string GetChatPreview(Chat chat)
    {
        string preview = chat.Prompts
            .OrderBy(prompt => prompt.CreatedAtUtc)
            .Select(prompt => prompt.Content.Trim())
            .FirstOrDefault(content =>
                !string.IsNullOrWhiteSpace(content) &&
                !IsChatSessionCommand(content))
            ?? "(boş sohbet)";

        const int maxLength = 60;
        return preview.Length <= maxLength
            ? preview
            : $"{preview[..maxLength]}...";
    }

    private static bool IsChatSessionCommand(string content)
    {
        string command = content
            .Split(' ', 2, StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault()?
            .ToLowerInvariant()
            ?? string.Empty;

        return command is "/yenichat" or
            "/sohbetler" or
            "/chatsec" or
            "/chatsil";
    }

    private static string GetRelativeAge(DateTime createdAtUtc)
    {
        TimeSpan age = DateTime.UtcNow - createdAtUtc;
        if (age.TotalDays >= 1)
        {
            return $"{Math.Max(1, (int)age.TotalDays)} gün önce";
        }

        if (age.TotalHours >= 1)
        {
            return $"{Math.Max(1, (int)age.TotalHours)} saat önce";
        }

        return $"{Math.Max(0, (int)age.TotalMinutes)} dakika önce";
    }
}
