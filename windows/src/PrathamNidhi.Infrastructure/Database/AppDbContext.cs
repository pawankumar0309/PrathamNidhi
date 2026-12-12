using Microsoft.Data.Sqlite;

namespace PrathamNidhi.Infrastructure.Database;

/// <summary>Opens encrypted SQLCipher .hdbx connections cleanly.</summary>
public sealed class AppDbContext
{
    private static int _sqlCipherInitialized;
    private readonly string _connectionString;

    public AppDbContext(string dbPath, string encryptionKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dbPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(encryptionKey);

        EnsureSqlCipherLoaded();
        SqliteConnectionStringBuilder builder = new()
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Password = encryptionKey
        };
        _connectionString = builder.ToString();
    }

    public async Task<SqliteConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        SqliteConnection connection = new(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private static void EnsureSqlCipherLoaded()
    {
        if (Interlocked.Exchange(ref _sqlCipherInitialized, 1) == 0)
        {
            SQLitePCL.Batteries_V2.Init();
        }
    }
}
