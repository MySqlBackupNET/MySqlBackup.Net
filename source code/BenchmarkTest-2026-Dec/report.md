# Performance Benchmark (MySqlBackup.NET, MySqlDump, MySQL.EXE)

## Date: December 27, 2026 - Based on v2.7.1 & MySqlBackup.NET.RawBytes (.NET 10.0 & .NET Framework 4.8)

This benchmark compares:
- **`MySqlBackup.NET.MySqlConnector` v2.7.1** (`.NET 10.0` & `.NET Framework 4.8`, Single Thread & Parallel)
- **`MySqlBackup.NET.RawBytes` v0.1.0** ([GitHub Repository](https://github.com/MySqlBackupNET/MySqlBackup.NET.RawBytes)) (`.NET 10.0` & `.NET Framework 4.8`, dependency-free direct wire-protocol raw-byte exporter)
- Native **`mysqldump.exe`** (MySQL `8.0.34` & MySQL `8.4.13 LTS`)

All tests ran against the same **400,000-row, 46-column all-data-types InnoDB database (`db1`)** hosted on a RAM Disk.

- **Benchmark Source Code:** [`source code/BenchmarkTest-2026-Dec/src`](https://github.com/MySqlBackupNET/MySqlBackup.Net/tree/master/source%20code/BenchmarkTest-2026-Dec/src)
- **How to Replicate This Test:** [`how-to-setup-the-benchmark-test.md`](https://github.com/MySqlBackupNET/MySqlBackup.Net/blob/master/source%20code/BenchmarkTest-2026-Dec/how-to-setup-the-benchmark-test.md)
- **MySqlBackup.NET.RawBytes Project:** https://github.com/MySqlBackupNET/MySqlBackup.NET.RawBytes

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
Clients Tested       :
  - MySqlBackup.NET.RawBytes v0.1.0 (Release x64, .NET 10.0.16 & .NET Framework 4.8.9310.0)
  - MySqlBackup.NET.MySqlConnector v2.7.1 (Release x64, .NET 10.0.16 & .NET Framework 4.8.9310.0)
  - mysqldump.exe v8.0.34 (Win64)
  - mysqldump.exe v8.4.13 LTS (Win64)
Methodology          : 5 runs per method; fastest and slowest runs dropped,
                       reporting the Middle 3 Trimmed Average.
```

---

### Export Benchmark Results (Middle 3 of 5 Runs, Fastest to Slowest)

| Rank | Tool / Runtime / Mode | Middle 3 Avg | Min | Max | Output Size | Throughput | vs `mysqldump 8.0.34` |
|---:|---|---:|---:|---:|---:|---:|---:|
| 1 | **`MySqlBackup.NET.RawBytes` (.NET 10.0)** | **3.054 s** | **3.027 s** | 3.135 s | 669.81 MB | **219.33 MB/s** | **3.13x faster** |
| 2 | **`MySqlBackup.NET.RawBytes` (.NET Framework 4.8)** | **3.286 s** | **3.117 s** | 3.388 s | 669.81 MB | **203.83 MB/s** | **2.91x faster** |
| 3 | **`MySqlBackup.NET` v2.7.1 (.NET 10.0, Single Thread)** | **7.708 s** | 7.651 s | 8.766 s | 568.50 MB | **73.76 MB/s** | **1.24x faster** |
| 4 | **`MySqlBackup.NET` v2.7.1 (.NET 10.0, Parallel)** | **7.712 s** | 7.441 s | 8.671 s | 568.50 MB | **73.72 MB/s** | **1.24x faster** |
| 5 | **`mysqldump.exe` 8.0.34** | **9.571 s** | 9.412 s | 9.666 s | 566.98 MB | 59.24 MB/s | **1.00x (Baseline)** |
| 6 | **`mysqldump.exe` 8.4.13 LTS** | **9.646 s** | 9.611 s | 9.707 s | 566.98 MB | 58.78 MB/s | 0.99x |
| 7 | **`MySqlBackup.NET` v2.7.1 (.NET Framework 4.8, Parallel)** | **12.100 s** | 11.729 s | 12.198 s | 568.50 MB | 46.98 MB/s | 1.26x slower |
| 8 | **`MySqlBackup.NET` v2.7.1 (.NET Framework 4.8, Single Thread)** | **17.540 s** | 17.319 s | 17.752 s | 568.50 MB | 32.41 MB/s | 1.83x slower |

```text
Middle-3 Average Export Time (lower is better)
MySqlBackup.NET.RawBytes [.NET 10.0]         | ███████ 3.054 s  (219.33 MB/s)
MySqlBackup.NET.RawBytes [.NET 4.8]          | ████████ 3.286 s  (203.83 MB/s)
MySqlBackup.NET v2.7.1   [.NET 10.0] (Seq)   | ███████████████████ 7.708 s  (73.76 MB/s)
MySqlBackup.NET v2.7.1   [.NET 10.0] (Par)   | ███████████████████ 7.712 s  (73.72 MB/s)
mysqldump.exe 8.0.34                         | ████████████████████████ 9.571 s  (59.24 MB/s)
mysqldump.exe 8.4.13 LTS                     | ████████████████████████ 9.646 s  (58.78 MB/s)
MySqlBackup.NET v2.7.1   [.NET 4.8]  (Par)   | ██████████████████████████████ 12.100 s  (46.98 MB/s)
MySqlBackup.NET v2.7.1   [.NET 4.8]  (Seq)   | ███████████████████████████████████████████ 17.540 s  (32.41 MB/s)
```

#### All 5 Sorted Runs per Method (Dropped Min / Max Shown Outside Bold)

| Method | All 5 Sorted Runs (seconds) | Middle 3 Avg |
|---|---|---:|
| `MySqlBackup.NET.RawBytes` (.NET 10.0) | `3.027`, **3.031, 3.062, 3.070**, `3.135` | **3.054 s** |
| `MySqlBackup.NET.RawBytes` (.NET Framework 4.8) | `3.117`, **3.251, 3.263, 3.345**, `3.388` | **3.286 s** |
| `MySqlBackup.NET` v2.7.1 (.NET 10.0, Single Thread) | `7.651`, **7.693, 7.700, 7.730**, `8.766` | **7.708 s** |
| `MySqlBackup.NET` v2.7.1 (.NET 10.0, Parallel) | `7.441`, **7.559, 7.666, 7.910**, `8.671` | **7.712 s** |
| `mysqldump.exe` 8.0.34 | `9.412`, **9.477, 9.602, 9.634**, `9.666` | **9.571 s** |
| `mysqldump.exe` 8.4.13 LTS | `9.611`, **9.623, 9.638, 9.677**, `9.707` | **9.646 s** |
| `MySqlBackup.NET` v2.7.1 (.NET Framework 4.8, Parallel) | `11.729`, **12.064, 12.117, 12.118**, `12.198` | **12.100 s** |
| `MySqlBackup.NET` v2.7.1 (.NET Framework 4.8, Single Thread) | `17.319`, **17.439, 17.492, 17.690**, `17.752` | **17.540 s** |

---

### `MySqlBackup.NET.RawBytes` Restore & Data Integrity Verification (`db1` -> `db2`)

To verify that the raw wire-protocol export preserves every MySQL data type without loss or corruption, a dump created by `MySqlBackup.NET.RawBytes` (`669.81 MB`, exported in `3.214 s`) was restored into a brand-new `db2` database using `RestoreEngine` (`64.652 s`) and verified at both the raw-byte and full-table checksum level:

- **Row 1 Raw Byte Comparison (`db1.sample1` `id = 1` vs `db2.sample1` `id = 1`):**
  - **`46 / 46` columns EXACT byte-for-byte match (`0` mismatches)** across every data type (`blob`, `longblob`, `binary`, `varbinary`, `bit`, `json`, `geometry`, `point`, `linestring`, `polygon`, `multipoint`, `multilinestring`, `multipolygon`, `geomcollection`, `decimal`, `float`, `double`, `date`, `time`, `datetime`, `timestamp`, `year`, `enum`, `set`, `text`).
- **Full Database `CHECKSUM TABLE` Verification (All 400,000 rows / 18.4 million cells):**

| Table | `db1` Rows | `db2` Rows | `db1` Checksum | `db2` Checksum | Status |
|---|---:|---:|---:|---:|---|
| `sample1` | 100,000 | 100,000 | `1798795607` | `1798795607` | **IDENTICAL** |
| `sample2` | 100,000 | 100,000 | `1798795607` | `1798795607` | **IDENTICAL** |
| `sample3` | 100,000 | 100,000 | `1798795607` | `1798795607` | **IDENTICAL** |
| `sample4` | 100,000 | 100,000 | `1798795607` | `1798795607` | **IDENTICAL** |

---

### Key Findings

1. **The July 2025 raw-bytes hypothesis was validated beyond expectations:**
   - In the July 2025 report, we hypothesized that bypassing ADO.NET and intermediate `.NET` object conversion (`DateTime`, `decimal`, `string`, etc.) to stream MySQL wire-protocol bytes directly into SQL literals could close the gap with `mysqldump.exe`.
   - `MySqlBackup.NET.RawBytes` did not just close the gap: it exported `db1` in **3.054 s (`219.33 MB/s`) on `.NET 10.0`** and **3.286 s (`203.83 MB/s`) on `.NET Framework 4.8`**, **~3x faster than native `mysqldump.exe` (`9.571 s`)** and **5.34x faster than `MySqlBackup.NET` v2.7.1 Single Thread on `.NET Framework 4.8` (`17.540 s`)**.
   - Notably, `.NET Framework 4.8` (`3.286 s`) nearly tied `.NET 10.0` (`3.054 s`) because eliminating per-cell object allocations removes the GC and boxing overhead that historically slowed down `.NET Framework`.
   - *(Output size note: `RawBytes` produced `669.81 MB` vs `567-568.5 MB` due to hex literal encoding of binary/geometry columns, yet still completed in less than one-third the time. `RawBytes` ran with `UseTls = false` on local loopback `127.0.0.1:3309`.)*
2. **`MySqlBackup.NET` v2.7.1 on `.NET 10.0` also beats native `mysqldump.exe` by ~24%:**
   - Even with standard ADO.NET (`MySqlConnector`), moving `MySqlBackup.NET` v2.7.1 from `.NET Framework 4.8` (`17.540 s` single-thread) to **`.NET 10.0`** (`7.708 s`) delivered a **2.28x speedup**, beating both `mysqldump.exe 8.0.34` (`9.571 s`) and `mysqldump.exe 8.4.13 LTS` (`9.646 s`).
3. **Parallel Processing still matters greatly on `.NET Framework 4.8`:**
   - On `.NET Framework 4.8`, `EnableParallelProcessing = true` cut export time by **31%** (`17.540 s` -> `12.100 s`).
   - On `.NET 10.0`, single-threaded SQL serialization is already fast enough to saturate the single MySQL connection stream (~73.7 MB/s), so Single Thread (`7.708 s`) and Parallel (`7.712 s`) perform identically.
4. **Recommended Export Settings for `MySqlBackup.NET` v2.7.1:**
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