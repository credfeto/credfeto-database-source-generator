using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.Database.Tests.Helpers;
using FunFair.Test.Common;
using FunFair.Test.Infrastructure.Mocks;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace Credfeto.Database.Tests;

public sealed class BaseDatabaseTests : TestBase
{
    private const int MAX_RETRIES = 3;
    private const string OPERATION_NAME = "ExecuteAsync";
    private const int MAX_TIME_ADVANCES = 500;
    private static readonly TimeSpan TimeAdvanceStep = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan RealTimeSettleStep = TimeSpan.FromMilliseconds(10);

    private static TestDatabase CreateInstance(
        FakeTimeProvider timeProvider,
        IEnumerable<Func<CancellationToken, ValueTask<DbConnection>>> connectionResponses
    )
    {
        return new TestDatabase(timeProvider: timeProvider, connectionResponses: connectionResponses);
    }

    private static TestDatabase CreateInstance(
        IEnumerable<Func<CancellationToken, ValueTask<DbConnection>>> connectionResponses
    )
    {
        return new TestDatabase(connectionResponses);
    }

    private static Func<CancellationToken, ValueTask<DbConnection>>[] TransientFailures(int count)
    {
        return [.. Enumerable.Range(start: 0, count: count).Select(_ => FailTransiently())];
    }

    private static Func<CancellationToken, ValueTask<DbConnection>> FailTransiently()
    {
        return _ => throw new TransientTestException();
    }

    private static Func<CancellationToken, ValueTask<DbConnection>> Succeed(DbConnection connection)
    {
        return _ => ValueTask.FromResult(connection);
    }

    private static async Task<T> RunWithFakeTimeAsync<T>(
        FakeTimeProvider timeProvider,
        Func<Task<T>> operation,
        CancellationToken cancellationToken
    )
    {
        Task<T> task = operation();

        for (int advance = 0; !task.IsCompleted && advance < MAX_TIME_ADVANCES; ++advance)
        {
            timeProvider.Advance(TimeAdvanceStep);

            // Yielding alone advanced the clock before the next retry delay was scheduled, so pause briefly in real time
            await Task.Delay(delay: RealTimeSettleStep, cancellationToken: cancellationToken);
        }

        Assert.True(task.IsCompleted, userMessage: "Operation should have completed once retry delays elapsed");

        return await task;
    }

    private static Task<bool> RunWithFakeTimeAsync(
        FakeTimeProvider timeProvider,
        Func<ValueTask> operation,
        CancellationToken cancellationToken
    )
    {
        return RunWithFakeTimeAsync(
            timeProvider: timeProvider,
            operation: CompleteAsync,
            cancellationToken: cancellationToken
        );

        async Task<bool> CompleteAsync()
        {
            await operation();

            return true;
        }
    }

    private static void AssertRetriesLogged(TestDatabase db, int expectedRetries)
    {
        Assert.Equal(expected: expectedRetries, actual: db.Retries.Count);

        for (int index = 0; index < expectedRetries; ++index)
        {
            RetryLogEntry retry = db.Retries[index];
            Assert.Equal(expected: index + 1, actual: retry.RetryCount);
            Assert.Equal(expected: MAX_RETRIES, actual: retry.MaxRetries);
            Assert.Equal(expected: OPERATION_NAME, actual: retry.OperationName);
            Assert.IsType<TransientTestException>(retry.Exception);
            Assert.True(retry.Delay > TimeSpan.Zero, userMessage: "Every retry, including the first, should wait");
        }
    }

    [Fact]
    public async Task ExecuteAsync_WithSuccessfulGetConnection_CallsAction()
    {
        DbConnection connection = GetSubstitute<DbConnection>();
        bool actionCalled = false;
        TestDatabase db = CreateInstance([Succeed(connection)]);

        await db.ExecuteAsync(
            action: (_, _) =>
            {
                actionCalled = true;

                return ValueTask.CompletedTask;
            },
            cancellationToken: this.CancellationToken()
        );

        Assert.True(actionCalled, userMessage: "Action should have been called");
        Assert.Equal(expected: 1, actual: db.ConnectionAttempts);
        Assert.Empty(db.Retries);
    }

    [Fact]
    public async Task ExecuteAsync_WithNonTransientException_ThrowsWithoutRetrying()
    {
        TestDatabase db = CreateInstance([_ => throw new InvalidOperationException(message: "Non-transient error")]);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            db.ExecuteAsync(action: (_, _) => ValueTask.CompletedTask, cancellationToken: this.CancellationToken())
                .AsTask()
        );

        Assert.Equal(expected: 1, actual: db.ConnectionAttempts);
        Assert.Empty(db.Retries);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(MAX_RETRIES)]
    public async Task ExecuteAsync_WithTransientExceptionsThenSuccess_RetriesAndCallsActionAsync(int failures)
    {
        FakeTimeProvider timeProvider = MockDateTimeSources.Past;
        DbConnection connection = GetSubstitute<DbConnection>();
        bool actionCalled = false;

        TestDatabase db = CreateInstance(
            timeProvider: timeProvider,
            // Sort order: connection attempt order (transient failures first, then success)
            [.. TransientFailures(failures), Succeed(connection)]
        );

        CancellationToken cancellationToken = this.CancellationToken();

        await RunWithFakeTimeAsync(
            timeProvider: timeProvider,
            operation: () =>
                db.ExecuteAsync(
                    action: (_, _) =>
                    {
                        actionCalled = true;

                        return ValueTask.CompletedTask;
                    },
                    cancellationToken: cancellationToken
                ),
            cancellationToken: cancellationToken
        );

        Assert.True(actionCalled, userMessage: "Action should have been called after retrying");
        Assert.Equal(expected: failures + 1, actual: db.ConnectionAttempts);
        AssertRetriesLogged(db: db, expectedRetries: failures);
    }

    [Fact]
    public async Task ExecuteAsync_WithPersistentTransientException_RetriesThreeTimesThenThrows()
    {
        FakeTimeProvider timeProvider = MockDateTimeSources.Past;
        TestDatabase db = CreateInstance(timeProvider: timeProvider, TransientFailures(MAX_RETRIES + 1));

        CancellationToken cancellationToken = this.CancellationToken();

        await Assert.ThrowsAsync<TransientTestException>(() =>
            RunWithFakeTimeAsync(
                timeProvider: timeProvider,
                operation: () =>
                    db.ExecuteAsync(action: (_, _) => ValueTask.CompletedTask, cancellationToken: cancellationToken),
                cancellationToken: cancellationToken
            )
        );

        Assert.Equal(expected: MAX_RETRIES + 1, actual: db.ConnectionAttempts);
        AssertRetriesLogged(db: db, expectedRetries: MAX_RETRIES);
        Assert.Contains(collection: db.Retries, filter: retry => retry.Delay.Ticks % TimeSpan.TicksPerSecond != 0);
    }

    [Fact]
    public async Task ExecuteAsync_WhenCancelledDuringRetryDelay_ThrowsWithoutRetrying()
    {
        FakeTimeProvider timeProvider = MockDateTimeSources.Past;
        TestDatabase db = CreateInstance(timeProvider: timeProvider, TransientFailures(MAX_RETRIES + 1));

        using (
            CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(
                this.CancellationToken()
            )
        )
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            {
                Task execution = db.ExecuteAsync(
                        action: (_, _) => ValueTask.CompletedTask,
                        cancellationToken: cancellationTokenSource.Token
                    )
                    .AsTask();

                await cancellationTokenSource.CancelAsync();

                await execution;
            });
        }

        Assert.Equal(expected: 1, actual: db.ConnectionAttempts);
        Assert.Single(db.Retries);
    }

    [Fact]
    public async Task ExecuteAsync_Generic_WithSuccessfulGetConnection_ReturnsExpectedResult()
    {
        const int EXPECTED_RESULT = 42;
        DbConnection connection = GetSubstitute<DbConnection>();
        TestDatabase db = CreateInstance([Succeed(connection)]);

        int result = await db.ExecuteAsync<int>(
            action: (_, _) => ValueTask.FromResult(EXPECTED_RESULT),
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: EXPECTED_RESULT, actual: result);
        Assert.Empty(db.Retries);
    }

    [Fact]
    public async Task ExecuteAsync_Generic_WithNonTransientException_ThrowsWithoutRetrying()
    {
        TestDatabase db = CreateInstance([_ => throw new InvalidOperationException(message: "Non-transient error")]);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            db.ExecuteAsync<int>(action: (_, _) => ValueTask.FromResult(0), cancellationToken: this.CancellationToken())
                .AsTask()
        );

        Assert.Equal(expected: 1, actual: db.ConnectionAttempts);
        Assert.Empty(db.Retries);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(MAX_RETRIES)]
    public async Task ExecuteAsync_Generic_WithTransientExceptionsThenSuccess_ReturnsExpectedResultAsync(int failures)
    {
        const int EXPECTED_RESULT = 99;
        FakeTimeProvider timeProvider = MockDateTimeSources.Past;
        DbConnection connection = GetSubstitute<DbConnection>();

        TestDatabase db = CreateInstance(
            timeProvider: timeProvider,
            // Sort order: connection attempt order (transient failures first, then success)
            [.. TransientFailures(failures), Succeed(connection)]
        );

        CancellationToken cancellationToken = this.CancellationToken();

        int result = await RunWithFakeTimeAsync(
            timeProvider: timeProvider,
            operation: () =>
                db.ExecuteAsync<int>(
                        action: (_, _) => ValueTask.FromResult(EXPECTED_RESULT),
                        cancellationToken: cancellationToken
                    )
                    .AsTask(),
            cancellationToken: cancellationToken
        );

        Assert.Equal(expected: EXPECTED_RESULT, actual: result);
        Assert.Equal(expected: failures + 1, actual: db.ConnectionAttempts);
        AssertRetriesLogged(db: db, expectedRetries: failures);
    }

    [Fact]
    public async Task ExecuteAsync_Generic_WithPersistentTransientException_RetriesThreeTimesThenThrows()
    {
        FakeTimeProvider timeProvider = MockDateTimeSources.Past;
        TestDatabase db = CreateInstance(timeProvider: timeProvider, TransientFailures(MAX_RETRIES + 1));

        CancellationToken cancellationToken = this.CancellationToken();

        await Assert.ThrowsAsync<TransientTestException>(() =>
            RunWithFakeTimeAsync(
                timeProvider: timeProvider,
                operation: () =>
                    db.ExecuteAsync<int>(
                            action: (_, _) => ValueTask.FromResult(0),
                            cancellationToken: cancellationToken
                        )
                        .AsTask(),
                cancellationToken: cancellationToken
            )
        );

        Assert.Equal(expected: MAX_RETRIES + 1, actual: db.ConnectionAttempts);
        AssertRetriesLogged(db: db, expectedRetries: MAX_RETRIES);
    }
}
