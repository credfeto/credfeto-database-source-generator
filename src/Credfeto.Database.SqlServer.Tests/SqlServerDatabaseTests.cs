using System;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.Database.SqlServer.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace Credfeto.Database.SqlServer.Tests;

public sealed class SqlServerDatabaseTests : TestBase
{
    private const string VALID_CONNECTION_STRING =
        "Server=localhost,1;Database=test;User Id=sa;Password=test;Encrypt=false;TrustServerCertificate=true;Connection Timeout=1";

    private static SqlServerDatabase CreateInstance()
    {
        return CreateInstance(NullLogger<SqlServerDatabase>.Instance);
    }

    private static SqlServerDatabase CreateInstance(ILogger<SqlServerDatabase> logger)
    {
        IOptions<SqlServerConfiguration> options = GetSubstitute<IOptions<SqlServerConfiguration>>();
        options.Value.Returns(new SqlServerConfiguration(VALID_CONNECTION_STRING));

        return new SqlServerDatabase(configuration: options, logger: logger);
    }

    private static SqlException CreateSqlExceptionWithError(int errorNumber)
    {
        SqlError sqlError = SqlExceptionFactory.CreateSqlError(errorNumber);

        return SqlExceptionFactory.CreateSqlException(sqlError);
    }

    private static SqlException CreateSqlExceptionWithNoErrors()
    {
        return SqlExceptionFactory.CreateSqlException();
    }

    private static bool InvokeIsTransientException(SqlServerDatabase instance, Exception exception)
    {
        MethodInfo method = typeof(SqlServerDatabase).GetMethod(
            "IsTransientException",
            BindingFlags.Instance | BindingFlags.NonPublic
        ) ?? throw new InvalidOperationException("Cannot find IsTransientException method");

        return (bool)(
            method.Invoke(obj: instance, parameters: [exception])
            ?? throw new InvalidOperationException("IsTransientException returned null")
        );
    }

    private static void InvokeLogAndDispatchTransientExceptions(
        SqlServerDatabase instance,
        Exception exception,
        string operationName,
        in TimeSpan delay,
        int retryCount,
        int maxRetries
    )
    {
        MethodInfo method = typeof(SqlServerDatabase).GetMethod(
            "LogAndDispatchTransientExceptions",
            BindingFlags.Instance | BindingFlags.NonPublic
        ) ?? throw new InvalidOperationException("Cannot find LogAndDispatchTransientExceptions method");

        // Sort order: LogAndDispatchTransientExceptions parameter order
        method.Invoke(obj: instance, parameters: [exception, operationName, delay, retryCount, maxRetries]);
    }

    [Fact]
    public void Constructor_WithNullConfigurationValue_ThrowsArgumentNullException()
    {
        IOptions<SqlServerConfiguration> options = GetSubstitute<IOptions<SqlServerConfiguration>>();
        ILogger<SqlServerDatabase> logger = NullLogger<SqlServerDatabase>.Instance;

        Assert.Throws<ArgumentNullException>(() => new SqlServerDatabase(configuration: options, logger: logger));
    }

    [Fact]
    public void Constructor_WithValidArguments_CreatesInstance()
    {
        SqlServerDatabase instance = CreateInstance();

        Assert.NotNull(instance);
    }

    [Fact]
    public void IsTransientException_WithNonSqlException_ReturnsFalse()
    {
        SqlServerDatabase instance = CreateInstance();
        Exception exception = new InvalidOperationException("not a sql exception");

        bool result = InvokeIsTransientException(instance: instance, exception: exception);

        Assert.False(result, userMessage: "Non-SqlException should not be transient");
    }

    [Fact]
    public void IsTransientException_WithSqlExceptionWithNoErrors_ReturnsFalse()
    {
        SqlServerDatabase instance = CreateInstance();
        SqlException sqlException = CreateSqlExceptionWithNoErrors();

        bool result = InvokeIsTransientException(instance: instance, exception: sqlException);

        Assert.False(result, userMessage: "SqlException with no errors should not be transient");
    }

    [Theory]
    [InlineData(50000)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(9999)]
    public static void IsTransientException_WithSqlExceptionWithNonTransientError_ReturnsFalse(int errorNumber)
    {
        SqlServerDatabase instance = CreateInstance();
        SqlException sqlException = CreateSqlExceptionWithError(errorNumber: errorNumber);

        bool result = InvokeIsTransientException(instance: instance, exception: sqlException);

        Assert.False(
            result,
            userMessage: $"SqlException with non-transient error code {errorNumber} should not be transient"
        );
    }

    [Theory]
    [InlineData(40501)]
    [InlineData(10928)]
    [InlineData(10929)]
    [InlineData(10053)]
    [InlineData(10054)]
    [InlineData(10060)]
    [InlineData(40197)]
    [InlineData(40540)]
    [InlineData(40613)]
    [InlineData(40143)]
    [InlineData(1205)]
    [InlineData(233)]
    [InlineData(64)]
    [InlineData(53)]
    [InlineData(20)]
    [InlineData(-2)]
    public static void IsTransientException_WithTransientSqlErrorCode_ReturnsTrue(int errorNumber)
    {
        SqlServerDatabase instance = CreateInstance();
        SqlException sqlException = CreateSqlExceptionWithError(errorNumber: errorNumber);

        bool result = InvokeIsTransientException(instance: instance, exception: sqlException);

        Assert.True(result, userMessage: $"SqlException with error code {errorNumber} should be transient");
    }

    [Fact]
    public void FormatException_WithNonSqlException_ReturnsFormattedStringContainingContext()
    {
        InvalidOperationException exception = new("test error message");

        string result = SqlServerDatabase.FormatException(exception: exception, context: "usp_TestProcedure");

        Assert.Contains(
            expectedSubstring: "usp_TestProcedure",
            actualString: result,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Fact]
    public void FormatException_WithSqlException_ReturnsFormattedStringContainingContext()
    {
        SqlException sqlException = CreateSqlExceptionWithError(errorNumber: 1234);

        string result = SqlServerDatabase.FormatException(exception: sqlException, context: "usp_TestSqlProc");

        Assert.Contains(
            expectedSubstring: "usp_TestSqlProc",
            actualString: result,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Fact]
    public void FormatException_WithSqlExceptionWithMultipleErrors_NumbersEachErrorAfterTheHeader()
    {
        SqlError error1 = SqlExceptionFactory.CreateSqlError(
            errorNumber: 100,
            message: "First error",
            procedure: "usp_Proc1"
        );
        SqlError error2 = SqlExceptionFactory.CreateSqlError(
            errorNumber: 200,
            message: "Second error",
            procedure: "usp_Proc2"
        );
        SqlException sqlException = SqlExceptionFactory.CreateSqlException(error1, error2);

        string result = SqlServerDatabase.FormatException(exception: sqlException, context: "usp_Multiple");

        Assert.Contains(
            expectedSubstring: "3: Error 100. Proc: usp_Proc1: First error",
            actualString: result,
            comparisonType: StringComparison.Ordinal
        );
        Assert.Contains(
            expectedSubstring: "4: Error 200. Proc: usp_Proc2: Second error",
            actualString: result,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Fact]
    public void FormatException_WithSqlExceptionWithNoErrors_ReturnsFormattedStringContainingContext()
    {
        SqlException sqlException = CreateSqlExceptionWithNoErrors();

        string result = SqlServerDatabase.FormatException(exception: sqlException, context: "usp_NoErrors");

        Assert.Contains(
            expectedSubstring: "usp_NoErrors",
            actualString: result,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Fact]
    public Task ExecuteAsync_WithNonExistentServer_ThrowsException()
    {
        SqlServerDatabase instance = CreateInstance();

        return Assert.ThrowsAnyAsync<Exception>(async () =>
            await instance.ExecuteAsync(
                action: (_, _) => ValueTask.CompletedTask,
                cancellationToken: System.Threading.CancellationToken.None
            )
        );
    }

    [Fact]
    public Task ExecuteAsync_Generic_WithNonExistentServer_ThrowsException()
    {
        SqlServerDatabase instance = CreateInstance();

        return Assert.ThrowsAnyAsync<Exception>(async () =>
            await instance.ExecuteAsync<int>(
                action: (_, _) => ValueTask.FromResult(42),
                cancellationToken: System.Threading.CancellationToken.None
            )
        );
    }

    [Theory]
    [InlineData(1, 3, 2)]
    [InlineData(2, 5, 7)]
    [InlineData(4, 4, 16)]
    public static void LogAndDispatchTransientExceptions_WithRetryDetails_LogsTheGivenRetryDetails(
        int retryCount,
        int maxRetries,
        int delaySeconds
    )
    {
        CapturingLogger<SqlServerDatabase> logger = new();
        SqlServerDatabase instance = CreateInstance(logger);
        TimeSpan delay = TimeSpan.FromSeconds(delaySeconds);

        InvokeLogAndDispatchTransientExceptions(
            instance: instance,
            exception: CreateSqlExceptionWithError(errorNumber: 40501),
            operationName: "retry-details-operation",
            delay: delay,
            retryCount: retryCount,
            maxRetries: maxRetries
        );

        CapturedLogEntry entry = Assert.Single(logger.Entries);
        Assert.Equal(expected: retryCount, actual: entry.Values["retryCount"]);
        Assert.Equal(expected: maxRetries, actual: entry.Values["maxRetries"]);
        Assert.Equal(expected: delay, actual: entry.Values["delay"]);
        Assert.Contains(
            expectedSubstring: $"on attempt {retryCount} of {maxRetries}. Current delay is {delay}",
            actualString: entry.Message,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Fact]
    public void LogAndDispatchTransientExceptions_WithNonSqlException_LogsWarningWithRetryDetails()
    {
        CapturingLogger<SqlServerDatabase> logger = new();
        SqlServerDatabase instance = CreateInstance(logger);
        InvalidOperationException exception = new("test");

        InvokeLogAndDispatchTransientExceptions(
            instance: instance,
            exception: exception,
            operationName: "test-operation",
            delay: TimeSpan.FromSeconds(1),
            retryCount: 1,
            maxRetries: 3
        );

        AssertSingleTransientWarning(
            logger: logger,
            exception: exception,
            expectedTypeName: nameof(InvalidOperationException),
            expectedOperationName: "test-operation",
            expectedDelay: TimeSpan.FromSeconds(1),
            expectedRetryCount: 1,
            expectedMaxRetries: 3
        );
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LogAndDispatchTransientExceptions_WithLoggerEnablement_LogsOnlyWhenEnabled(bool loggingEnabled)
    {
        IOptions<SqlServerConfiguration> options = GetSubstitute<IOptions<SqlServerConfiguration>>();
        options.Value.Returns(new SqlServerConfiguration(VALID_CONNECTION_STRING));
        ILogger<SqlServerDatabase> logger = GetSubstitute<ILogger<SqlServerDatabase>>();
        logger.IsEnabled(Arg.Any<LogLevel>()).Returns(loggingEnabled);
        SqlServerDatabase instance = new(configuration: options, logger: logger);

        InvokeLogAndDispatchTransientExceptions(
            instance: instance,
            exception: CreateSqlExceptionWithError(errorNumber: 40501),
            operationName: "test-operation",
            delay: TimeSpan.FromSeconds(1),
            retryCount: 1,
            maxRetries: 3
        );

        bool logged = logger
            .ReceivedCalls()
            .Any(static call => StringComparer.Ordinal.Equals(x: call.GetMethodInfo().Name, y: nameof(ILogger.Log)));
        Assert.Equal(expected: loggingEnabled, actual: logged);
    }

    [Fact]
    public void LogAndDispatchTransientExceptions_WithSqlException_LogsWarningWithRetryDetails()
    {
        CapturingLogger<SqlServerDatabase> logger = new();
        SqlServerDatabase instance = CreateInstance(logger);
        SqlException sqlException = CreateSqlExceptionWithError(errorNumber: 40501);

        InvokeLogAndDispatchTransientExceptions(
            instance: instance,
            exception: sqlException,
            operationName: "sql-operation",
            delay: TimeSpan.FromSeconds(4),
            retryCount: 2,
            maxRetries: 3
        );

        AssertSingleTransientWarning(
            logger: logger,
            exception: sqlException,
            expectedTypeName: nameof(SqlException),
            expectedOperationName: "sql-operation",
            expectedDelay: TimeSpan.FromSeconds(4),
            expectedRetryCount: 2,
            expectedMaxRetries: 3
        );
    }

    private static void AssertSingleTransientWarning(
        CapturingLogger<SqlServerDatabase> logger,
        Exception exception,
        string expectedTypeName,
        string expectedOperationName,
        in TimeSpan expectedDelay,
        int expectedRetryCount,
        int expectedMaxRetries
    )
    {
        CapturedLogEntry entry = Assert.Single(logger.Entries);
        Assert.Equal(expected: LogLevel.Warning, actual: entry.LogLevel);
        Assert.Same(expected: exception, actual: entry.Exception);
        Assert.Equal(expected: expectedTypeName, actual: entry.Values["typeName"]);
        Assert.Equal(expected: expectedRetryCount, actual: entry.Values["retryCount"]);
        Assert.Equal(expected: expectedMaxRetries, actual: entry.Values["maxRetries"]);
        Assert.Equal(expected: expectedDelay, actual: entry.Values["delay"]);
        Assert.Contains(
            expectedSubstring: "Calling Stored Procedure: " + expectedOperationName,
            actualString: Assert.IsType<string>(entry.Values["details"]),
            comparisonType: StringComparison.Ordinal
        );
    }
}
