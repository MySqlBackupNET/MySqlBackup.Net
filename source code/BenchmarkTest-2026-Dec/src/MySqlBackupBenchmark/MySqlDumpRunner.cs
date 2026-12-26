using System.Diagnostics;
using System.Security.Cryptography;

namespace MySqlBackupBenchmark;

public static class MySqlDumpRunner
{
    public static BenchmarkResult Run(BenchmarkConfig config, int iteration, string outputFile, string label)
    {
        if (!File.Exists(config.MySqlDumpPath))
        {
            throw new FileNotFoundException($"mysqldump.exe not found at '{config.MySqlDumpPath}'.");
        }

        if (File.Exists(outputFile))
        {
            File.Delete(outputFile);
        }

        string arguments =
            $"--no-defaults --host={config.Host} --port={config.Port} --user={config.User} " +
            $"--single-transaction --quick --routines --triggers --events " +
            $"--default-character-set=utf8mb4 --result-file=\"{outputFile}\" {config.Database}";

        var psi = new ProcessStartInfo
        {
            FileName = config.MySqlDumpPath,
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardError = true,
            RedirectStandardOutput = false,
            CreateNoWindow = true
        };

        if (!string.IsNullOrEmpty(config.Password))
        {
            psi.EnvironmentVariables["MYSQL_PWD"] = config.Password;
        }

        var sw = Stopwatch.StartNew();
        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start mysqldump.exe.");

        string stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();
        sw.Stop();

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"mysqldump.exe exited with code {process.ExitCode}.{Environment.NewLine}{stderr}");
        }

        long bytes = new FileInfo(outputFile).Length;
        string? sha256 = config.ComputeSha256 ? ComputeFileSha256(outputFile) : null;
        return new BenchmarkResult(label, iteration, sw.Elapsed, bytes, sha256);
    }

    internal static string ComputeFileSha256(string filePath)
    {
        using var sha = SHA256.Create();
        using var stream = File.OpenRead(filePath);
        byte[] hash = sha.ComputeHash(stream);
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }
}
