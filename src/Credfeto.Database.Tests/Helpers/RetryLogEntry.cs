using System;
using System.Diagnostics;

namespace Credfeto.Database.Tests.Helpers;

[DebuggerDisplay("{OperationName}: {RetryCount}/{MaxRetries} after {Delay}")]
internal sealed record RetryLogEntry(
    Exception Exception,
    string OperationName,
    TimeSpan Delay,
    int RetryCount,
    int MaxRetries
);
