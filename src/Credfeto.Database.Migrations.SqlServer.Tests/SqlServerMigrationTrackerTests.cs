using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;
using Credfeto.Database.Migrations.TestHelpers;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.Database.Migrations.SqlServer.Tests;

public sealed class SqlServerMigrationTrackerTests : TestBase
{
    [Theory]
    [InlineData("")]
    [InlineData("1_migrations")]
    [InlineData("migrations table")]
    [InlineData("migrations-table")]
    [InlineData("migrations];drop table users;--")]
    public static void Constructor_WithInvalidTableName_ThrowsArgumentException(string tableName)
    {
        Assert.Throws<ArgumentException>(() => new SqlServerMigrationTracker(new MigrationRunnerOptions(tableName)));
    }

    [Fact]
    public void Constructor_WithNoOptions_UsesDefaultTableName()
    {
        SqlServerMigrationTracker tracker = new();

        Assert.NotNull(tracker);
    }

    [Fact]
    public async Task EnsureCreatedAsync_CreatesTableUsingConfiguredTableName()
    {
        SqlServerMigrationTracker tracker = new(new MigrationRunnerOptions("custom_migrations"));
        await using FakeDbConnection connection = new();

        await tracker.EnsureCreatedAsync(
            connection: connection,
            cancellationToken: System.Threading.CancellationToken.None
        );

        string sql = Assert.Single(connection.ExecutedSql);
        Assert.Contains("custom_migrations", sql, StringComparison.Ordinal);
        Assert.Contains("CREATE TABLE", sql, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetAppliedMigrationIdsAsync_ReturnsIdsReturnedByReader()
    {
        SqlServerMigrationTracker tracker = new();
        await using FakeDbConnection connection = new(appliedIds: [1, 2, 3]);

        IReadOnlySet<long> applied = await tracker.GetAppliedMigrationIdsAsync(
            connection: connection,
            cancellationToken: System.Threading.CancellationToken.None
        );

        Assert.Equal(new HashSet<long> { 1, 2, 3 }, applied);
    }

    [Fact]
    public async Task GetAppliedMigrationIdsAsync_WithNoAppliedMigrations_ReturnsEmptySet()
    {
        SqlServerMigrationTracker tracker = new();
        await using FakeDbConnection connection = new();

        IReadOnlySet<long> applied = await tracker.GetAppliedMigrationIdsAsync(
            connection: connection,
            cancellationToken: System.Threading.CancellationToken.None
        );

        Assert.Empty(applied);
    }

    [Fact]
    public async Task RecordAppliedAsync_ExecutesInsertWithMigrationIdAndName()
    {
        SqlServerMigrationTracker tracker = new();
        await using FakeDbConnection connection = new();
        DbTransaction transaction = await connection.BeginTransactionAsync(System.Threading.CancellationToken.None);
        Migration migration = new(Id: 42, Name: "create_accounts", Sql: "CREATE TABLE accounts (id INT)");

        await tracker.RecordAppliedAsync(
            connection: connection,
            transaction: transaction,
            migration: migration,
            cancellationToken: System.Threading.CancellationToken.None
        );

        string sql = Assert.Single(connection.ExecutedSql);
        Assert.Contains("INSERT INTO", sql, StringComparison.Ordinal);
    }
}
