using System;

namespace MoneyBackend.Options
{
    public class PostgresOptions
    {
        public int? MajorVersion { get; set; }

        public int? MinorVersion { get; set; }
    }

    public class HostingOptions
    {
        public string[] Cors { get; set; } = Array.Empty<string>();

        public PostgresOptions? PostgresOptions { get; set; }
    }
}
