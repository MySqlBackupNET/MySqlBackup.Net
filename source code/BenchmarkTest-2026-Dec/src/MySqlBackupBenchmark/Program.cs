using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using MySqlConnector;
using MySqlBackupBenchmark;

try
{
    var config = BenchmarkConfig.ParseArgs(args, out bool showHelp);
    if (showHelp)
    {
        BenchmarkConfig.PrintHelp();
        return 0;
    }

    Console.WriteLine("======================================================================");
    Console.WriteLine($"  Runtime        : {RuntimeInformation.FrameworkDescription}");
    Console.WriteLine($"  Mode           : {config.Mode}");
    Console.WriteLine($"  Target Schema  : {config.Database}");
    Console.WriteLine($"  MySQL Server   : {config.Host}:{config.Port} (user: {config.User})");
    Console.WriteLine($"  Output Folder  : {config.OutputDirectory}");
    Console.WriteLine($"  MaxSqlLength   : {config.MaxSqlLength:N0} bytes");
    Console.WriteLine($"  Iterations     : {config.Iterations} (Middle 3 trimmed average)");
    Console.WriteLine("----------------------------------------------------------------------");

    PrintSchemaStats(config);
    Directory.CreateDirectory(config.OutputDirectory);

    var methods = new List<(string Key, string Name, Func<int, string, BenchmarkResult> Run)>();

    if (config.Mode == "all" || config.Mode == "mysqldump")
    {
        string dumpLabel = $"mysqldump.exe ({GetMySqlDumpShortVersion(config.MySqlDumpPath)})";
        methods.Add(("mysqldump", dumpLabel, (iter, path) => MySqlDumpRunner.Run(config, iter, path, dumpLabel)));
    }

    if (config.Mode == "all" || config.Mode == "backup-seq")
    {
        string label = $"MySqlBackup.NET [{MySqlBackupRunner.RuntimeLabel}] (Single Thread)";
        methods.Add(("backup_seq", label, (iter, path) => MySqlBackupRunner.Run(config, iter, path, enableParallelProcessing: false)));
    }

    if (config.Mode == "all" || config.Mode == "backup-par")
    {
        string label = $"MySqlBackup.NET [{MySqlBackupRunner.RuntimeLabel}] (Parallel)";
        methods.Add(("backup_par", label, (iter, path) => MySqlBackupRunner.Run(config, iter, path, enableParallelProcessing: true)));
    }

    foreach (var (key, name, run) in methods)
    {
        Console.WriteLine();
        Console.WriteLine($"[Method] {name}");
        var methodResults = new List<BenchmarkResult>();

        for (int iter = 1; iter <= config.Iterations; iter++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            string file = Path.Combine(config.OutputDirectory, $"{config.Database}_{key}_iter{iter}.sql");
            var res = run(iter, file);
            methodResults.Add(res);

            string shaInfo = res.Sha256 != null ? $" | SHA256: {res.Sha256.Substring(0, 12)}..." : "";
            Console.WriteLine(
                $"  Run {iter}/{config.Iterations} : {res.Elapsed.TotalSeconds,8:F3} s | " +
                $"{res.OutputMB,8:F2} MB | {res.ThroughputMBps,7:F2} MB/s{shaInfo}");

            if (!config.KeepOutputFiles && File.Exists(file))
            {
                File.Delete(file);
            }
        }

        PrintMethodTrimmedStats(name, methodResults);
    }

    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine();
    Console.Error.WriteLine($"[ERROR] {ex.Message}");
    return 1;
}

static string GetMySqlDumpShortVersion(string exePath)
{
    try
    {
        var psi = new ProcessStartInfo
        {
            FileName = exePath,
            Arguments = "--version",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };
        using var p = Process.Start(psi);
        string output = p?.StandardOutput.ReadToEnd() ?? "";
        p?.WaitForExit();
        int idx = output.IndexOf("Ver ", StringComparison.OrdinalIgnoreCase);
        if (idx >= 0)
        {
            string rest = output.Substring(idx + 4).Trim();
            int sp = rest.IndexOf(' ');
            return sp > 0 ? rest.Substring(0, sp) : rest;
        }
    }
    catch { }
    return Path.GetFileName(exePath);
}

static void PrintSchemaStats(BenchmarkConfig config)
{
    using var conn = new MySqlConnection(config.BuildConnectionString());
    conn.Open();
    Console.WriteLine($"  Server Version : {conn.ServerVersion}");

    using var cmd = new MySqlCommand(@"
        SELECT
            COUNT(*) AS table_count,
            COALESCE(SUM(table_rows), 0) AS est_rows,
            COALESCE(SUM(data_length), 0) AS data_bytes,
            COALESCE(SUM(index_length), 0) AS index_bytes
        FROM information_schema.tables
        WHERE table_schema = @schema
          AND table_type = 'BASE TABLE';", conn);
    cmd.Parameters.AddWithValue("@schema", config.Database);

    using var reader = cmd.ExecuteReader();
    if (reader.Read())
    {
        long tables = reader.GetInt64("table_count");
        long estRows = Convert.ToInt64(reader["est_rows"]);
        double dataMB = Convert.ToDouble(reader["data_bytes"]) / (1024.0 * 1024.0);
        double indexMB = Convert.ToDouble(reader["index_bytes"]) / (1024.0 * 1024.0);
        Console.WriteLine($"  Schema Stats   : {tables} tables | ~{estRows:N0} est. rows | Data: {dataMB:F2} MB | Index: {indexMB:F2} MB");
    }
}

static void PrintMethodTrimmedStats(string name, List<BenchmarkResult> results)
{
    var sorted = results.OrderBy(r => r.Elapsed).ToList();
    var middle = sorted.Count >= 5
        ? sorted.Skip(1).Take(sorted.Count - 2).ToList()
        : sorted;

    double midAvgSec = middle.Average(r => r.Elapsed.TotalSeconds);
    double allAvgSec = sorted.Average(r => r.Elapsed.TotalSeconds);
    double avgMB = middle.Average(r => r.OutputMB);
    double avgMBps = avgMB / midAvgSec;

    Console.WriteLine(
        $"  => RESULT_CSV|{name}|{midAvgSec.ToString("F3", CultureInfo.InvariantCulture)}|" +
        $"{sorted.First().Elapsed.TotalSeconds.ToString("F3", CultureInfo.InvariantCulture)}|" +
        $"{sorted.Last().Elapsed.TotalSeconds.ToString("F3", CultureInfo.InvariantCulture)}|" +
        $"{avgMB.ToString("F2", CultureInfo.InvariantCulture)}|" +
        $"{avgMBps.ToString("F2", CultureInfo.InvariantCulture)}|" +
        $"{string.Join(",", sorted.Select(r => r.Elapsed.TotalSeconds.ToString("F3", CultureInfo.InvariantCulture)))}");
    Console.WriteLine(
        $"  [Middle {middle.Count} Avg] {midAvgSec:F3} s (All {sorted.Count} Avg: {allAvgSec:F3} s | Min: {sorted.First().Elapsed.TotalSeconds:F3} s | Max: {sorted.Last().Elapsed.TotalSeconds:F3} s | {avgMBps:F2} MB/s)");
}
