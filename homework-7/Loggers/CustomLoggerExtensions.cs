namespace homework_7.Loggers;

public static class CustomLoggerExtensions
{
    public static void AddFile(this ILoggingBuilder builder, string filePath)
    {
        builder.AddProvider(new FileLoggerProvider(filePath));
    }
}