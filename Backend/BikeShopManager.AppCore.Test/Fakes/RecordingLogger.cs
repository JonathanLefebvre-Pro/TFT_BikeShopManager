using Microsoft.Extensions.Logging;

namespace BikeShopManager.AppCore.Test;

/// <summary>Logger that keeps every entry written, to check what was logged.</summary>
public class RecordingLogger<T> : ILogger<T>
{
    /// <summary>
    /// One log entry : its level, its exception and its formatted message.
    /// </summary>
    public record Entry(LogLevel Level, Exception? Exception, string Message);

    /// <summary>
    /// Every entry written, in order.
    /// </summary>
    public List<Entry> Entries { get; } = [];

    /// <summary>
    /// Scopes are not recorded : returns null.
    /// </summary>
    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    /// <summary>
    /// Every level is enabled, so nothing is filtered out.
    /// </summary>
    public bool IsEnabled(LogLevel logLevel) => true;

    /// <summary>
    /// Records the entry with its formatted message.
    /// </summary>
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
