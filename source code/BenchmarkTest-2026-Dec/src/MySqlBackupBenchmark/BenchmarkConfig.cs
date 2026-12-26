namespace MySqlBackupBenchmark;

public sealed class BenchmarkConfig
{
    public string Mode { get; set; } = "all";
    public string Host { get; set; } = "127.0.0.1";
    public int Port { get; set; } = 3309;
    public string User { get; set; } = "root";
    public string Password { get; set; } = "";
    public string Database { get; set; } = "db1";
    public string MySqlDumpPath { get; set; } = @"D:\mysql\mysql8\bin\mysqldump.exe";
    public string OutputDirectory { get; set; } = @"D:\RamDisk\bench_out";
    public int Iterations { get; set; } = 5;
    public int MaxSqlLength { get; set; } = 1024 * 1024;
    public bool KeepOutputFiles { get; set; } = false;
    public bool ComputeSha256 { get; set; } = false;

    public string BuildConnectionString()
    {
        var builder = new MySqlConnector.MySqlConnectionStringBuilder
        {
            Server = Host,
            Port = (uint)Port,
            UserID = User,
            Password = Password,
            Database = Database,
            CharacterSet = "utf8mb4",
            AllowZeroDateTime = true,
            ConvertZeroDateTime = true,
            DefaultCommandTimeout = 0,
            ConnectionTimeout = 30
        };
        return builder.ConnectionString;
    }

    public static BenchmarkConfig ParseArgs(string[] args, out bool showHelp)
    {
        showHelp = false;
        var config = new BenchmarkConfig
        {
            Password = Environment.GetEnvironmentVariable("MYSQL_PWD") ?? ""
        };

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            string NextValue() => i + 1 < args.Length
                ? args[++i]
                : throw new ArgumentException($"Missing value for option '{arg}'.");

            switch (arg.ToLowerInvariant())
            {
                case "-h":
                case "--help":
                    showHelp = true;
                    return config;
                case "--mode":
                    config.Mode = NextValue().ToLowerInvariant();
                    break;
                case "--host":
                    config.Host = NextValue();
                    break;
                case "--port":
                    config.Port = int.Parse(NextValue());
                    break;
                case "-u":
                case "--user":
                    config.User = NextValue();
                    break;
                case "-p":
                case "--password":
                    config.Password = NextValue();
                    break;
                case "-d":
                case "--database":
                    config.Database = NextValue();
                    break;
                case "--mysqldump":
                    config.MySqlDumpPath = NextValue();
                    break;
                case "--output":
                    config.OutputDirectory = NextValue();
                    break;
                case "-n":
                case "--iterations":
                    config.Iterations = Math.Max(1, int.Parse(NextValue()));
                    break;
                case "--max-sql-length":
                    config.MaxSqlLength = int.Parse(NextValue());
                    break;
                case "--keep-files":
                    config.KeepOutputFiles = true;
                    break;
                case "--sha256":
                    config.ComputeSha256 = true;
                    break;
                default:
                    throw new ArgumentException($"Unknown argument: '{arg}'. Use --help for usage.");
            }
        }

        return config;
    }

    public static void PrintHelp()
    {
        Console.WriteLine(
            "MySqlBackup.NET vs mysqldump.exe Benchmark Runner (December 2026)\n\n" +
            "Options:\n" +
            "  --mode <mode>             all | mysqldump | backup-seq | backup-par\n" +
            "  --host <host>             MySQL host (default: 127.0.0.1)\n" +
            "  --port <port>             MySQL port (default: 3309)\n" +
            "  -u, --user <user>         MySQL user (default: root)\n" +
            "  -p, --password <pwd>      MySQL password (or set MYSQL_PWD env var)\n" +
            "  -d, --database <db>       Target schema (default: db1)\n" +
            "  --mysqldump <path>        Path to mysqldump.exe\n" +
            "  --output <dir>            Output directory for temporary .sql files\n" +
            "  -n, --iterations <num>    Runs per method (default: 5; reports middle 3 avg)\n" +
            "  --max-sql-length <bytes>  MySqlBackup ExportInfo.MaxSqlLength (default: 1048576)\n" +
            "  --keep-files              Keep generated .sql files after each run\n" +
            "  --sha256                  Compute SHA-256 checksum for each output file\n" +
            "  -h, --help                Show this help message\n");
    }
}
