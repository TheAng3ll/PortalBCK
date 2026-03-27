namespace Portal.Infrastructure;

public static class DatabaseConnection
{
    public static bool IsSqlite(string? connectionString) =>
        !string.IsNullOrEmpty(connectionString) &&
        (connectionString.Contains("Data Source=", StringComparison.OrdinalIgnoreCase) ||
         connectionString.Contains("Filename=", StringComparison.OrdinalIgnoreCase));
}
