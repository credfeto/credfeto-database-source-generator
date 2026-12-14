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
        return this.ExecuteWithRetriesAsync(func: ExecAsync, cancellationToken: cancellationToken);

        async ValueTask<T> ExecAsync()
        {
            await using (DbConnection connection = await this.GetConnectionAsync(cancellationToken))
            {
                return await action(arg1: connection, arg2: cancellationToken);
            }
        }
    }

    public ValueTask ExecuteAsync(
        Func<DbConnection, CancellationToken, ValueTask> action,
        CancellationToken cancellationToken
    )
    {
        return this.ExecuteWithRetriesAsync(func: ExecAsync, cancellationToken: cancellationToken);

        async ValueTask ExecAsync()
        {
            await using (DbConnection connection = await this.GetConnectionAsync(cancellationToken))
            {
                await action(arg1: connection, arg2: cancellationToken);
            }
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
                operationName: arguments.Context.OperationKey ?? string.Empty,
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

    private async ValueTask ExecuteWithRetriesAsync(Func<ValueTask> func, CancellationToken cancellationToken)
    {
        ResilienceContext context = ResilienceContextPool.Shared.Get(
            operationKey: OPERATION_NAME,
            cancellationToken: cancellationToken
        );

        try
        {
            await this._retryPipeline.ExecuteAsync(callback: static (_, f) => f(), context: context, state: func);
        }
        finally
        {
            ResilienceContextPool.Shared.Return(context);
        }
    }

    private async ValueTask<TReturn> ExecuteWithRetriesAsync<TReturn>(
        Func<ValueTask<TReturn>> func,
        CancellationToken cancellationToken
    )
    {
        ResilienceContext context = ResilienceContextPool.Shared.Get(
            operationKey: OPERATION_NAME,
            cancellationToken: cancellationToken
        );

        try
        {
            return await this._retryPipeline.ExecuteAsync(
                callback: static (_, f) => f(),
                context: context,
                state: func
            );
        }
        finally
        {
            ResilienceContextPool.Shared.Return(context);
        }
    }
}
