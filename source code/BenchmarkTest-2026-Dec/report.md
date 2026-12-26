![https://adriancs.com/wp-content/uploads/2025/07/pietro-mattia-zXqizKxnbBU-unsplash-2.jpg](https://adriancs.com/wp-content/uploads/2025/07/pietro-mattia-zXqizKxnbBU-unsplash-2.jpg)

# Performance Benchmark (MySqlBackup.NET, MySqlDump, MySQL.EXE)

## Date: December 27, 2026 - Based on v2.7.1 (.NET 10.0 & .NET Framework 4.8)

This benchmark compares **`MySqlBackup.NET.MySqlConnector` v2.7.1** running on both **`.NET 10.0`** and **`.NET Framework 4.8`** against native **`mysqldump.exe` (MySQL 8.0.34 & MySQL 8.4.13 LTS)** on the same **400,000-row, 46-column all-data-types InnoDB database (`db1`)** hosted on a RAM Disk.

- **Benchmark Source Code:** [`source code/BenchmarkTest-2026-Dec/src`](https://github.com/MySqlBackupNET/MySqlBackup.Net/tree/master/source%20code/BenchmarkTest-2026-Dec/src)
- **How to Replicate This Test:** [`how-to-setup-the-benchmark-test.md`](https://github.com/MySqlBackupNET/MySqlBackup.Net/blob/master/source%20code/BenchmarkTest-2026-Dec/how-to-setup-the-benchmark-test.md)

_Read more: [Understanding the Parallel Export Mechanism in MySqlBackup.NET](https://github.com/MySqlBackupNET/MySqlBackup.Net/wiki/Understanding-the-Parallel-Export-Mechanism-in-MySqlBackup.NET)_

---

### Test Environment & Parameters

```text
OS                   : Microsoft Windows 10 Pro x64 (10.0.19045)
CPU                  : Intel Core i7-4770S @ 3.10 GHz (4 cores / 8 threads)
RAM                  : 24 GB DDR3-1600 (3 x 8 GB Kingston KHX1600C10D3/8GX)
Storage (Server+Dump): RAM Disk (D:\RamDisk)
MySQL Server         : MySQL Community Server 8.0.34 (port 3309)
  - innodb_buffer_pool_size        = 512 MB (500M configured)
  - max_allowed_packet             = 999M
  - innodb_flush_log_at_trx_commit = 1
  - sql_mode                       = STRICT_TRANS_TABLES,NO_BACKSLASH_ESCAPES
  - character_set_server           = utf8mb4
Test Database (db1)  : InnoDB, 4 tables (sample1..sample4), 46 columns per table
                       (all MySQL data types: numeric, decimal, bit, temporal,
                       char/varchar, text/longtext, binary/blob, json, spatial
                       geometry, enum, set)
Total Rows           : 400,000 rows (100,000 rows per table)
Output Dump Size     : ~567 - 568.5 MB (.sql)
Clients Tested       :
  - MySqlBackup.NET.MySqlConnector v2.7.1 (Release x64, .NET 10.0.16)
  - MySqlBackup.NET.MySqlConnector v2.7.1 (Release x64, .NET Framework 4.8.9310.0)
  - mysqldump.exe v8.0.34 (Win64)
  - mysqldump.exe v8.4.13 LTS (Win64)
Methodology          : 5 runs per method; fastest and slowest runs dropped,
                       reporting the Middle 3 Trimmed Average.
```

---

### Export Benchmark Results (Middle 3 of 5 Runs, Fastest to Slowest)

| Rank | Tool / Runtime / Mode | Middle 3 Avg | Min | Max | Output Size | Throughput | Relative Speed |
|---:|---|---:|---:|---:|---:|---:|---:|
| 1 | **`MySqlBackup.NET` v2.7.1 (.NET 10.0, Single Thread)** | **7.708 s** | 7.651 s | 8.766 s | 568.50 MB | **73.76 MB/s** | **1.00x (Fastest)** |
| 2 | **`MySqlBackup.NET` v2.7.1 (.NET 10.0, Parallel)** | **7.712 s** | **7.441 s** | 8.671 s | 568.50 MB | **73.72 MB/s** | **1.00x (Tie)** |
| 3 | **`mysqldump.exe` 8.0.34** | **9.571 s** | 9.412 s | 9.666 s | 566.98 MB | 59.24 MB/s | 1.24x slower |
| 4 | **`mysqldump.exe` 8.4.13 LTS** | **9.646 s** | 9.611 s | 9.707 s | 566.98 MB | 58.78 MB/s | 1.25x slower |
| 5 | **`MySqlBackup.NET` v2.7.1 (.NET Framework 4.8, Parallel)** | **12.100 s** | 11.729 s | 12.198 s | 568.50 MB | 46.98 MB/s | 1.57x slower |
| 6 | **`MySqlBackup.NET` v2.7.1 (.NET Framework 4.8, Single Thread)** | **17.540 s** | 17.319 s | 17.752 s | 568.50 MB | 32.41 MB/s | 2.28x slower |

```text
Middle-3 Average Export Time (lower is better)
MySqlBackup.NET [.NET 10.0] (Single Thread) | ███████████████████ 7.708 s  (73.76 MB/s)
MySqlBackup.NET [.NET 10.0] (Parallel)      | ███████████████████ 7.712 s  (73.72 MB/s)
mysqldump.exe 8.0.34                        | ████████████████████████ 9.571 s  (59.24 MB/s)
mysqldump.exe 8.4.13 LTS                    | ████████████████████████ 9.646 s  (58.78 MB/s)
MySqlBackup.NET [.NET 4.8]  (Parallel)      | ██████████████████████████████ 12.100 s  (46.98 MB/s)
MySqlBackup.NET [.NET 4.8]  (Single Thread) | ███████████████████████████████████████████ 17.540 s  (32.41 MB/s)
```

#### All 5 Sorted Runs per Method (Dropped Min / Max Shown Outside Bold)

| Method | All 5 Sorted Runs (seconds) | Middle 3 Avg |
|---|---|---:|
| `MySqlBackup.NET` v2.7.1 (.NET 10.0, Single Thread) | `7.651`, **7.693, 7.700, 7.730**, `8.766` | **7.708 s** |
| `MySqlBackup.NET` v2.7.1 (.NET 10.0, Parallel) | `7.441`, **7.559, 7.666, 7.910**, `8.671` | **7.712 s** |
| `mysqldump.exe` 8.0.34 | `9.412`, **9.477, 9.602, 9.634**, `9.666` | **9.571 s** |
| `mysqldump.exe` 8.4.13 LTS | `9.611`, **9.623, 9.638, 9.677**, `9.707` | **9.646 s** |
| `MySqlBackup.NET` v2.7.1 (.NET Framework 4.8, Parallel) | `11.729`, **12.064, 12.117, 12.118**, `12.198` | **12.100 s** |
| `MySqlBackup.NET` v2.7.1 (.NET Framework 4.8, Single Thread) | `17.319`, **17.439, 17.492, 17.690**, `17.752` | **17.540 s** |

---

### Key Findings

1. **`MySqlBackup.NET` on `.NET 10.0` now outperforms native `mysqldump.exe` by ~24%:**
   - Running on `.NET 10.0` with `MySqlConnector`, `MySqlBackup.NET` v2.7.1 exported the 46-column all-data-types database in **7.71 s (73.7 MB/s)** compared to **9.57 s (59.2 MB/s)** for `mysqldump.exe 8.0.34` and **9.65 s (58.8 MB/s)** for `mysqldump.exe 8.4.13 LTS`.
   - Even with Run 1's JIT warmup included (`8.67 - 8.77 s`), `.NET 10.0` still finished ahead of `mysqldump.exe`; once Tiered JIT / Dynamic PGO warmed up (Runs 2-5), it consistently completed in **7.44 - 7.91 s**.
2. **Massive runtime leap from `.NET Framework 4.8` to `.NET 10.0` (2.28x faster single-threaded):**
   - Executing the exact same C# code and NuGet package (`MySqlBackup.NET.MySqlConnector` 2.7.1) on the exact same machine, `.NET 10.0` Single Thread (**7.708 s**) is **2.28x faster** than `.NET Framework 4.8` Single Thread (**17.540 s**).
3. **Parallel Processing still matters greatly on `.NET Framework 4.8`:**
   - On `.NET Framework 4.8`, `EnableParallelProcessing = true` cut export time by **31%** (`17.540 s` -> `12.100 s`), though `.NET Framework 4.8` still trails `mysqldump.exe` (`9.571 s`) on this dense 46-column schema.
   - On `.NET 10.0`, single-threaded SQL serialization is already fast enough to saturate the single MySQL connection stream (~73.7 MB/s), so Single Thread (`7.708 s`) and Parallel (`7.712 s`) perform identically.
4. **Recommended Export Settings for Maximum Speed:**
   ```csharp
   using (var conn = new MySqlConnection(constr))
   using (var cmd = conn.CreateCommand())
   using (var mb = new MySqlBackup(cmd))
   {
       conn.Open();

       mb.ExportInfo.EnableParallelProcessing = true;        // Big boost on .NET Framework 4.8
       mb.ExportInfo.MaxSqlLength = 1024 * 1024;             // 1 MB extended INSERT batches
       mb.ExportInfo.GetTotalRowsMode = GetTotalRowsMethod.Skip;
       mb.ExportToFile(@"D:\backup.sql");
   }
   ```

---

### Choosing Between `MySqlBackup.NET` and `mysqldump.exe`

- **Use `MySqlBackup.NET.MySqlConnector` (v2.7.1+) on `.NET 8 / 9 / 10`:** Faster than `mysqldump.exe` on export, zero external binary dependencies, full programmatic control (streaming to memory/zip/cloud, progress events, cancellation), and works in restricted hosting environments.
- **Use `mysqldump.exe` / `mysql.exe`:** Better suited when running on legacy `.NET Framework 4.8` against complex multi-type schemas, when you need MySQL-native DBA/replication flags (`--source-data`, GTID coordinates), or for standalone shell/cron scripts outside `.NET`.

---

_For historical reference (July 2025 v2.6 / v2.7 import tests and September 2021 v2.3.5 tests), see the previous sections below or the wiki history._

_Feature image credit: Photo by [Pietro Mattia](https://unsplash.com/@pietromattia?utm_content=creditCopyText&utm_medium=referral&utm_source=unsplash) on [Unsplash](https://unsplash.com/photos/a-group-of-men-riding-on-the-backs-of-horses-zXqizKxnbBU?utm_content=creditCopyText&utm_medium=referral&utm_source=unsplash)_
