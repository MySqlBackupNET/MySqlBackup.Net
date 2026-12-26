using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using MySqlConnector;

namespace MySqlBackupBenchmark;

public static class MySqlBackupRunner
{
    public static string RuntimeLabel => RuntimeInformation.FrameworkDescription.Trim();

    public static BenchmarkResult Run(
        BenchmarkConfig config,
        int iteration,
        string outputFile,
        bool enableParallelProcessing)
    {
        if (File.Exists(outputFile))
        {
            File.Delete(outputFile);
        }

        string modeLabel = enableParallelProcessing ? "Parallel" : "Single Thread";
        string methodName = $"MySqlBackup.NET [{RuntimeLabel}] ({modeLabel})";
        string connectionString = config.BuildConnectionString();

        var sw = Stopwatch.StartNew();

        using (var conn = new MySqlConnection(connectionString))
        using (var cmd = new MySqlCommand { Connection = conn, CommandTimeout = 0 })
        using (var mb = new MySqlBackup(cmd))
        {
            mb.ExportInfo.ExportTableStructure = true;
            mb.ExportInfo.AddDropTable = true;
            mb.ExportInfo.ExportRows = true;
            mb.ExportInfo.ExportViews = true;
            mb.ExportInfo.ExportProcedures = true;
            mb.ExportInfo.ExportFunctions = true;
            mb.ExportInfo.ExportTriggers = true;
            mb.ExportInfo.ExportEvents = true;
            mb.ExportInfo.AddCreateDatabase = false;
            mb.ExportInfo.MaxSqlLength = config.MaxSqlLength;
            mb.ExportInfo.RowsExportMode = RowsDataExportMode.Insert;
            mb.ExportInfo.GetTotalRowsMode = GetTotalRowsMethod.Skip;
            mb.ExportInfo.EnableParallelProcessing = enableParallelProcessing;
            mb.ExportInfo.TextEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

            conn.Open();
            mb.ExportToFile(outputFile);
            conn.Close();
        }

        sw.Stop();

        long bytes = new FileInfo(outputFile).Length;
        string? sha256 = config.ComputeSha256 ? MySqlDumpRunner.ComputeFileSha256(outputFile) : null;
        return new BenchmarkResult(methodName, iteration, sw.Elapsed, bytes, sha256);
    }
}
