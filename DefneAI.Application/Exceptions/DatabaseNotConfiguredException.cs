namespace DefneAI.Application.Exceptions;

public sealed class DatabaseNotConfiguredException()
    : Exception(
        "Veritabanı bağlantısı ayarlanmamış. " +
        "DEFNEAI_DB_CONNECTION ortam değişkenini tanımlayıp uygulamayı yeniden başlatın.");
