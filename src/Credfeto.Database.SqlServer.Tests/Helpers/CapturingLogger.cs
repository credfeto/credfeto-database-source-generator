using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace Credfeto.Database.SqlServer.Tests.Helpers;

internal sealed class CapturingLogger<T> : ILogger<T>
{
    private readonly List<CapturedLogEntry> _entries = [];

    public IReadOnlyList<CapturedLogEntry> Entries => this._entries;

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
    {
        return null;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return true;
    }

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter
    )
    {
        Dictionary<string, object?> values = [with(StringComparer.Ordinal)];

        if (state is IReadOnlyList<KeyValuePair<string, object?>> properties)
        {
            foreach (KeyValuePair<string, object?> property in properties)
            {
                values[property.Key] = property.Value;
            }
        }

        this._entries.Add(
            new(
                LogLevel: logLevel,
                Values: values,
                Exception: exception,
                Message: formatter(arg1: state, arg2: exception)
            )
        );
    }
}
