namespace SistemaDeportivo
{
    public static class RailwayConnectionString
    {
        public static string? GetPostgresConnectionString(IConfiguration configuration)
        {
            var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
            if (!string.IsNullOrWhiteSpace(databaseUrl))
            {
                return ConvertDatabaseUrl(databaseUrl);
            }

            return configuration.GetConnectionString("DefaultConnection");
        }

        private static string ConvertDatabaseUrl(string databaseUrl)
        {
            var uri = new Uri(databaseUrl);
            var userInfo = uri.UserInfo.Split(':', 2);
            var username = Uri.UnescapeDataString(userInfo[0]);
            var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;
            var database = uri.AbsolutePath.TrimStart('/');

            return string.Join(';', new[]
            {
                $"Host={uri.Host}",
                $"Port={uri.Port}",
                $"Database={database}",
                $"Username={username}",
                $"Password={password}",
                "SSL Mode=Prefer",
                "Trust Server Certificate=true"
            });
        }
    }
}
