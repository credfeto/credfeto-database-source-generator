using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Polly;
using Polly.Retry;

namespace Credfeto.Database;

public abstract class BaseDatabase : IDatabase
{
    private const int MAX_RETRIES = 3;
    private const string OPERATION_NAME = "ExecuteAsync";
    private static readonly TimeSpan BaseRetryDelay = TimeSpan.FromSeconds(2);

    private readonly ResiliencePipeline _retryPipeline;

    protected BaseDatabase()
        : this(TimeProvider.System) { }

    protected BaseDatabase(TimeProvider timeProvider)
    {
        this._retryPipeline = this.DefineRetryPipeline(timeProvider);
    }

    public ValueTask<T> ExecuteAsync<T>(
        Func<DbConnection, CancellationToken, ValueTask<T>> action,
        CancellationToken cancellationToken
    )
    {
        return this._retryPipeline.ExecuteAsync(
            callback: static (state, token) =>
                state.Database.ExecuteWithConnectionAsync(action: state.Action, cancellationToken: token),
            state: (Database: this, Action: action),
            cancellationToken: cancellationToken
        );
    }

    public ValueTask ExecuteAsync(
        Func<DbConnection, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken
    )
    {
        return this._retryPipeline.ExecuteAsync(
            callback: static (state, token) =>
                state.Database.ExecuteWithConnectionAsync(action: state.Action, cancellationToken: token),
            state: (Database: this, Action: action),
            cancellationToken: cancellationToken
        );
    }

    private async ValueTask<T> ExecuteWithConnectionAsync<T>(
        Func<DbConnection, CancellationToken, ValueTask<T>> action,
        CancellationToken cancellationToken
    )
    {
        await using (DbConnection connection = await this.GetConnectionAsync(cancellationToken))
        {
            return await action(arg1: connection, arg2: cancellationToken);
        }
    }

    private async ValueTask ExecuteWithConnectionAsync(
        Func<DbConnection, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken
    )
    {
        await using (DbConnection connection = await this.GetConnectionAsync(cancellationToken))
        {
            await action(arg1: connection, arg2: cancellationToken);
        }
    }

    private ResiliencePipeline DefineRetryPipeline(TimeProvider timeProvider)
    {
        return new ResiliencePipelineBuilder { TimeProvider = timeProvider }
            .AddRetry(
                new RetryStrategyOptions
                {
                    MaxRetryAttempts = MAX_RETRIES,
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    Delay = BaseRetryDelay,
                    ShouldHandle = new PredicateBuilder().Handle<Exception>(this.IsTransientException),
                    OnRetry = this.OnRetryAsync,
                }
            )
            .Build();
    }

    private ValueTask OnRetryAsync(OnRetryArguments<object> arguments)
    {
        if (arguments.Outcome.Exception is { } exception)
        {
            this.LogAndDispatchTransientExceptions(
                exception: exception,
                operationName: OPERATION_NAME,
                delay: arguments.RetryDelay,
                retryCount: arguments.AttemptNumber + 1,
                maxRetries: MAX_RETRIES
            );
        }

        return ValueTask.CompletedTask;
    }

    protected abstract bool IsTransientException(Exception exception);

    protected abstract void LogAndDispatchTransientExceptions(
        Exception exception,
        string operationName,
        in TimeSpan delay,
        int retryCount,
        int maxRetries
    );

    protected abstract ValueTask<DbConnection> GetConnectionAsync(CancellationToken cancellationToken);
}
