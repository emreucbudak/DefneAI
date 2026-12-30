using DefneAI.Application.Commands;

namespace DefneAI.Commands;

public sealed class ConsoleCommandDispatcher : IConsoleCommandDispatcher
{
    public string Dispatch(string command, string parameter)
    {
        if (!string.IsNullOrWhiteSpace(parameter))
        {
            return $"/{command} komutu parametre almaz.";
        }

        return command switch
        {
            "komutlar" => Help(),
            "nasilkullanilir" => HowToUse(),
            "neyapar" => WhatDoesItDo(),
            _ => throw new ArgumentException("Geçersiz konsol komutu.", nameof(command))
        };
    }

    private static string Help()
    {
        return """
            DefneAI - Komutlar

            Genel
            /komutlar         Tüm komutları ve ne işe yaradıklarını gösterir.
            /nasilkullanilir  Komutların kullanımını örneklerle açıklar.
            /neyapar          DefneAI'ın ne işe yaradığını açıklar.

            Sohbet
            /yenichat         Yeni bir sohbet oluşturur ve ona geçer.
            /sohbetler        Kayıtlı sohbetleri tarihleriyle listeler.
            /chatsec          Belirtilen sohbete geçer.
            /chatsil          Belirtilen veya aktif sohbeti siler.

            Model
            /modelekle        Yeni bir AI modeli ekler.
            /modellistele     Kayıtlı modelleri listeler.
            /modelguncelle    Kayıtlı bir modelin alanını günceller.
            /modelsil         Modeli pasif duruma getirir.

            Parametreler ve örnekler için /nasilkullanilir yazabilirsiniz.
            """;
    }

    private static string HowToUse()
    {
        return """
            Model ekleme

            /modelekle {modelAdı} {sağlayıcı} {apiKey} {amaç} {temperature} {priority} {açıklama}
            Örnek: /modelekle llama3.2 ollama local chat 0.7 1 Yerel sohbet modeli

            sağlayıcı    ollama, lmstudio, openai, openrouter, groq, deepseek, gemini
            apiKey       Boş bırakılamaz. Ollama ve LM Studio için herhangi bir değer yazın.
            amaç         coding, office, websearch, chat
            temperature  0 ile 2 arasında, noktayla yazılır.
            priority     0 veya daha büyük tam sayı. Küçük olan önce denenir.
            açıklama     Boşluk içerebilir.

            Model yönetimi

            /modellistele
            /modelguncelle {modelAdı/serviceId} {alan} {değer}
            Örnek: /modelguncelle llama3.2 temperature 0.3
            /modelsil {modelAdı/serviceId}

            Güncellenebilen alanlar: modelId, modelName, modelDescription, modelSystemPrompt,
            modelInstructions, temperature, apiKey, endpoint, serviceId, priorityNumber, isRemoved

            Sohbet

            /yenichat
            /sohbetler
            /chatsec {chatId}   Örnek: /chatsec 3
            /chatsil [chatId]   Numara yazılmazsa aktif sohbet silinir.

            Veritabanı

            Model komutları için PostgreSQL bağlantısını DEFNEAI_DB_CONNECTION
            ortam değişkeniyle tanımlayın.
            """;
    }

    private static string WhatDoesItDo()
    {
        return """
            DefneAI, geliştiriciler için hazırlanmış terminal tabanlı bir AI asistanıdır.
            İsteğinizi analiz eder ve amacına uygun kayıtlı modele yönlendirir.
            Önce bir çözüm önerir, onayınızı aldıktan sonra uygulamaya geçer.
            """;
    }
}
