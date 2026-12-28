using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Credfeto.Database.SqlServer.Tests.Helpers;

[DebuggerDisplay("{LogLevel}: {Message}")]
internal sealed record CapturedLogEntry(
    LogLevel LogLevel,
    IReadOnlyDictionary<string, object?> Values,
    Exception? Exception,
    string Message
);
