using Microsoft.Extensions.Logging;

namespace BikeShopManager.AppCore.Test;

/// <summary>Logger that keeps every entry written, to check what was logged.</summary>
public class RecordingLogger<T> : ILogger<T>
{
    public record Entry(LogLevel Level, Exception? Exception, string Message);

    public List<Entry> Entries { get; } = [];

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter
    )
    {
        Entries.Add(new Entry(logLevel, exception, formatter(state, exception)));
    }
}
