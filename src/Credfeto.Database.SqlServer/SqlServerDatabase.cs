using System;
using System.Collections.Frozen;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.Database.SqlServer.Extensions;
using Credfeto.Database.SqlServer.LoggingExtensions;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Credfeto.Database.SqlServer;

public sealed class SqlServerDatabase : BaseDatabase
{
    // SQL Server error numbers that are safe to retry:
    //   40501 service busy; 10928/10929 resource limit reached / server too busy;
    //   10053/10054 transport-level error (connection aborted / forcibly closed);
    //   10060 network-related error establishing a connection;
    //   40197/40540/40143 service error processing request, try again;
    //   40613 database not currently available; 1205 deadlock victim;
    //   233 error during connection initialisation before login;
    //   64 error during the login process (network name no longer available);
    //   53 (DBNETLIB) network-related error establishing a connection;
    //   20 (DBNETLIB) instance does not support encryption;
    //   -2 (DBNETLIB) timeout expired.
    private static readonly FrozenSet<int> TransientErrorNumbers =
    [
        40501,
        10928,
        10929,
        10053,
        10054,
        10060,
        40197,
        40540,
        40613,
        40143,
        1205,
        233,
        64,
        53,
        20,
        -2,
    ];

    private readonly SqlConnectionStringBuilder _connectionStringBuilder;
    private readonly ILogger<SqlServerDatabase> _logger;

    public SqlServerDatabase(IOptions<SqlServerConfiguration> configuration, ILogger<SqlServerDatabase> logger)
    {
        this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
        SqlServerConfiguration cfg = configuration.Value ?? throw new ArgumentNullException(nameof(configuration));
        this._connectionStringBuilder = [with(cfg.ConnectionString)];
    }

    protected override bool IsTransientException(Exception exception)
    {
        if (exception is SqlException sqlException)
        {
            return sqlException.Errors.OfType<SqlError>().Any(IsTransientError);
        }

        return false;
    }

    private static bool IsTransientError(SqlError err)
    {
        return TransientErrorNumbers.Contains(err.Number);
    }

    protected override void LogAndDispatchTransientExceptions(
        Exception exception,
        string operationName,
        in TimeSpan delay,
        int retryCount,
        int maxRetries
    )
    {
        this._logger.LogAndDispatchTransientException(
            typeName: exception.GetType().Name,
            retryCount: retryCount,
            maxRetries: maxRetries,
            delay: delay,
            FormatException(exception: exception, context: operationName),
            exception: exception
        );
    }

    public static string FormatException(Exception exception, string context)
    {
        int error = 0;

        StringBuilder sb = new StringBuilder().Append("Calling Stored Procedure: ").AppendLine(context).Append(++error);

        if (exception is SqlException sqlException)
        {
            sb = sb.Append("Calling Stored Procedure: ")
                .AppendLine(context)
                .Append(++error)
                .Append(": Error ")
                .Append(sqlException.Number)
                .Append(". Proc: ")
                .Append(sqlException.Procedure)
                .Append(": ")
                .AppendLine(sqlException.Message)
                .AppendErrorsFromException(sqlException: sqlException, initialError: ref error);
        }

        return sb.ToString();
    }

    protected override async ValueTask<DbConnection> GetConnectionAsync(CancellationToken cancellationToken)
    {
        SqlConnection connection = new(this._connectionStringBuilder.ConnectionString);

        await connection.OpenAsync(cancellationToken);

        return connection;
    }
}
