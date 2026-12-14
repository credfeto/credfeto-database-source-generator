using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Credfeto.Database.Tests.Helpers;

internal sealed class TestDatabase : BaseDatabase
{
    private readonly Queue<Func<CancellationToken, ValueTask<DbConnection>>> _connectionResponses;
    private readonly List<RetryLogEntry> _retries;

    public TestDatabase(IEnumerable<Func<CancellationToken, ValueTask<DbConnection>>> connectionResponses)
    {
        this._connectionResponses = new(connectionResponses);
        this._retries = [];
    }

    public TestDatabase(
        TimeProvider timeProvider,
        IEnumerable<Func<CancellationToken, ValueTask<DbConnection>>> connectionResponses
    )
        : base(timeProvider)
    {
        this._connectionResponses = new(connectionResponses);
        this._retries = [];
    }

    public int ConnectionAttempts { get; private set; }

    public IReadOnlyList<RetryLogEntry> Retries => this._retries;

    protected override bool IsTransientException(Exception exception)
    {
        return exception is TransientTestException;
    }

    protected override void LogAndDispatchTransientExceptions(
        Exception exception,
        string operationName,
        in TimeSpan delay,
        int retryCount,
        int maxRetries
    )
    {
        this._retries.Add(
            new(
                Exception: exception,
                OperationName: operationName,
                Delay: delay,
                RetryCount: retryCount,
                MaxRetries: maxRetries
            )
        );
    }

    protected override ValueTask<DbConnection> GetConnectionAsync(CancellationToken cancellationToken)
    {
        this.ConnectionAttempts++;

        if (this._connectionResponses.TryDequeue(out Func<CancellationToken, ValueTask<DbConnection>>? response))
        {
            return response(cancellationToken);
        }

        throw new InvalidOperationException(message: "No more connection responses configured");
    }
}
