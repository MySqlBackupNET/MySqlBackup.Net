namespace MySqlBackupBenchmark;

public sealed class BenchmarkResult
{
    public string MethodName { get; }
    public int Iteration { get; }
    public TimeSpan Elapsed { get; }
    public long OutputBytes { get; }
    public string? Sha256 { get; }

    public BenchmarkResult(string methodName, int iteration, TimeSpan elapsed, long outputBytes, string? sha256)
    {
        MethodName = methodName;
        Iteration = iteration;
        Elapsed = elapsed;
        OutputBytes = outputBytes;
        Sha256 = sha256;
    }

    public double OutputMB => OutputBytes / (1024.0 * 1024.0);
    public double ThroughputMBps => Elapsed.TotalSeconds > 0 ? OutputMB / Elapsed.TotalSeconds : 0;
}
