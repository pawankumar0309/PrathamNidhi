using Microsoft.Data.Sqlite;
using PrathamNidhi.Core.Interfaces;

namespace PrathamNidhi.Infrastructure.Database;

/// <summary>Creates the encrypted .hdbx file and all 10 core tables.</summary>
public sealed class SqlCipherDbInitializer : IDbInitializer
{
    public async Task InitializeAsync(string dbPath, string encryptionKey, CancellationToken cancellationToken = default)
    {
        string? directory = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        AppDbContext context = new(dbPath, encryptionKey);
        await using SqliteConnection connection = await context.OpenConnectionAsync(cancellationToken);
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = SchemaSql.CreateAllTablesSql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
