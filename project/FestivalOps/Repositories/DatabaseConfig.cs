namespace FestivalOps.Repositories;

/// <summary>
/// Central SQL Server connection configuration shared by both the Console
/// and Windows Forms entry points, so the server name is changed in one place.
/// </summary>
public static class DatabaseConfig
{
    /// <summary>
    /// Default connection string for local SQL Server. Server= must match the
    /// "Server name" shown in SQL Server Management Studio's login box
    /// (for example (localdb)\MSSQLLocalDB or localhost\SQLEXPRESS).
    /// Trusted_Connection signs in with Windows authentication, and
    /// TrustServerCertificate accepts the local server's self-signed certificate.
    /// </summary>
    public const string DefaultConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=festival_ops;Trusted_Connection=True;TrustServerCertificate=True;";

    /// <summary>
    /// Returns the FESTIVAL_DB environment variable when set, otherwise
    /// falls back to DefaultConnectionString.
    /// </summary>
    public static string GetConnectionString() =>
        Environment.GetEnvironmentVariable("FESTIVAL_DB") ?? DefaultConnectionString;
}
