using Npgsql;

namespace WtLab7Music.MinimalApi.Data;

public static class DatabaseConfiguration
{
    public static string GetConnectionString(IConfiguration config)
    {
        var databaseUrl = config["DATABASE_URL"];
        if (string.IsNullOrWhiteSpace(databaseUrl))
            return config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Configure DefaultConnection or DATABASE_URL.");

        var uri = new Uri(databaseUrl);
        var credentials = uri.UserInfo.Split(':', 2);
        if (credentials.Length != 2 || (uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
            throw new InvalidOperationException("Invalid PostgreSQL DATABASE_URL.");
        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(credentials[0]),
            Password = Uri.UnescapeDataString(credentials[1]),
            // Disable разрешён только для явно настроенной внутренней сети Render.
            SslMode = config["DB_INTERNAL"] == "true" ? SslMode.Disable : SslMode.Require
        }.ConnectionString;
    }
}
