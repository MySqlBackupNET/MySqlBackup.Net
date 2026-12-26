param(
    [string]$HostName = "127.0.0.1",
    [int]$Port = 3309,
    [string]$User = "root",
    [string]$Password = $env:MYSQL_PWD,
    [string]$Database = "db1",
    [string]$OutputDir = "D:\RamDisk\bench_out",
    [string]$MySqlDump80 = "D:\mysql\mysql8\bin\mysqldump.exe",
    [string]$MySqlDump84 = "",
    [int]$Iterations = 5,
    [int]$MaxSqlLength = 1048576,
    [switch]$Sha256
)

$ErrorActionPreference = 'Stop'
$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$projPath = Join-Path $scriptRoot 'MySqlBackupBenchmark\MySqlBackupBenchmark.csproj'

Write-Output "Building MySqlBackupBenchmark (Release x64 for net10.0 and net48)..."
dotnet build $projPath -c Release --nologo -v quiet
if ($LASTEXITCODE -ne 0) { throw "Build failed." }

$net10Exe = Join-Path $scriptRoot 'MySqlBackupBenchmark\bin\Release\net10.0\MySqlBackupBenchmark.exe'
$net48Exe = Join-Path $scriptRoot 'MySqlBackupBenchmark\bin\Release\net48\MySqlBackupBenchmark.exe'

$csvLines = New-Object System.Collections.Generic.List[string]

function Invoke-BenchStep {
    param(
        [string]$Title,
        [string]$ExePath,
        [string[]]$Arguments
    )
    Write-Output ""
    Write-Output "######################################################################"
    Write-Output "  STEP: $Title"
    Write-Output "######################################################################"
    if (Test-Path $OutputDir) {
        Get-ChildItem -Path $OutputDir -Force -ErrorAction SilentlyContinue | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
    }
    $prevEap = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    $output = & $ExePath @Arguments 2>&1
    $exitCode = $LASTEXITCODE
    $ErrorActionPreference = $prevEap
    foreach ($line in $output) {
        $text = "$line"
        Write-Output $text
        if ($text -match 'RESULT_CSV\|(.+)$') {
            $csvLines.Add($Matches[1])
        }
    }
    if ($exitCode -ne 0) {
        throw "Step '$Title' failed with exit code $exitCode"
    }
}

$commonArgs = @(
    '--host', $HostName,
    '--port', "$Port",
    '--user', $User,
    '--database', $Database,
    '--output', $OutputDir,
    '--iterations', "$Iterations",
    '--max-sql-length', "$MaxSqlLength"
)
if (-not [string]::IsNullOrEmpty($Password)) {
    $commonArgs += @('--password', $Password)
}
if ($Sha256) {
    $commonArgs += '--sha256'
}

if (Test-Path $MySqlDump80) {
    Invoke-BenchStep -Title "mysqldump.exe (8.0)" -ExePath $net10Exe -Arguments (@('--mode', 'mysqldump', '--mysqldump', $MySqlDump80) + $commonArgs)
}

if (-not [string]::IsNullOrEmpty($MySqlDump84) -and (Test-Path $MySqlDump84)) {
    Invoke-BenchStep -Title "mysqldump.exe (8.4 LTS)" -ExePath $net10Exe -Arguments (@('--mode', 'mysqldump', '--mysqldump', $MySqlDump84) + $commonArgs)
}

Invoke-BenchStep -Title "MySqlBackup.NET (.NET Framework 4.8) - Single Thread" -ExePath $net48Exe -Arguments (@('--mode', 'backup-seq') + $commonArgs)
Invoke-BenchStep -Title "MySqlBackup.NET (.NET Framework 4.8) - Parallel"      -ExePath $net48Exe -Arguments (@('--mode', 'backup-par') + $commonArgs)
Invoke-BenchStep -Title "MySqlBackup.NET (.NET 10.0) - Single Thread"          -ExePath $net10Exe -Arguments (@('--mode', 'backup-seq') + $commonArgs)
Invoke-BenchStep -Title "MySqlBackup.NET (.NET 10.0) - Parallel"               -ExePath $net10Exe -Arguments (@('--mode', 'backup-par') + $commonArgs)

Write-Output ""
Write-Output "======================================================================"
Write-Output "  COMBINED SUMMARY (Middle 3 of $Iterations Runs, Sorted Fastest to Slowest)"
Write-Output "======================================================================"

$rows = foreach ($c in $csvLines) {
    $parts = $c -split '\|'
    [PSCustomObject]@{
        Method     = $parts[0]
        Mid3AvgSec = [double]$parts[1]
        MinSec     = [double]$parts[2]
        MaxSec     = [double]$parts[3]
        SizeMB     = [double]$parts[4]
        MBps       = [double]$parts[5]
        AllSorted  = $parts[6]
    }
}

$sortedRows = $rows | Sort-Object Mid3AvgSec
$fastest = ($sortedRows | Select-Object -First 1).Mid3AvgSec

$finalTable = $sortedRows | ForEach-Object {
    [PSCustomObject]@{
        Method       = $_.Method
        'Mid3Avg(s)' = [math]::Round($_.Mid3AvgSec, 3)
        'Min(s)'     = [math]::Round($_.MinSec, 3)
        'Max(s)'     = [math]::Round($_.MaxSec, 3)
        'Size(MB)'   = [math]::Round($_.SizeMB, 2)
        'MB/s'       = [math]::Round($_.MBps, 2)
        'Ratio'      = ('{0:F2}x' -f ($_.Mid3AvgSec / $fastest))
        'AllRuns(s)' = $_.AllSorted
    }
}

$finalTable | Format-Table -AutoSize | Out-String -Width 240
$csvOut = Join-Path $scriptRoot 'benchmark_results_db1.csv'
$finalTable | Export-Csv -Path $csvOut -NoTypeInformation
Write-Output "Saved CSV to: $csvOut"
