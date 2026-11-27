using System;

namespace CodeArena.Data
{
    public static class DatabaseConfig
    {
        public static string ConnectionString
        {
            get
            {
                var value = Environment.GetEnvironmentVariable("CODEARENA_ORACLE_CONNECTION_STRING");
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new InvalidOperationException(
                        "Set CODEARENA_ORACLE_CONNECTION_STRING before starting CodeArena.");
                }
                return value;
            }
        }
    }
}
