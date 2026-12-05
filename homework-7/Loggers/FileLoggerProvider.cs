namespace homework_7.Loggers;

public class FileLoggerProvider(string filePath) : ILoggerProvider
{
    public void Dispose() {}

    public ILogger CreateLogger(string categoryName) => new FileLogger(filePath, categoryName);
}