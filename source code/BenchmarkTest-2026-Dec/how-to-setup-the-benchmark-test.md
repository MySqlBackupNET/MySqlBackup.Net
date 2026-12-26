# How to Setup and Replicate the December 2026 Benchmark Test

This guide explains how to reproduce the **December 2026** benchmark comparing **`MySqlBackup.NET` v2.7.1** (running on both **`.NET Framework 4.8`** and **`.NET 10.0`**) against native **`mysqldump.exe` (MySQL 8.0.34 & 8.4.13 LTS)** on a **400,000-row, 46-column all-data-types InnoDB database (`db1`)** hosted on a RAM Disk.

---

## 1. Prerequisites

- **OS:** Windows 10 / 11 x64
- **RAM:** At least 8 GB free RAM (for a 4-10 GB RAM Disk + MySQL InnoDB buffer pool + `.sql` dump files)
- **.NET SDK & Targeting Packs:**
  - [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`net10.0`)
  - [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net48) (`net48`)
- **MySQL Binaries:**
  - **MySQL Community Server 8.0.34** (Win64 ZIP archive) for the server + `mysqldump.exe 8.0.34`
  - **MySQL Community Server 8.4.13 LTS** (Win64 ZIP archive, `mysql-8.4.13-winx64.zip`) for `mysqldump.exe 8.4.13`
- **RAM Disk Software:** Any Windows RAM Disk driver mounted to a folder or drive letter (e.g., `D:\RamDisk` or `R:\`), sized to at least **4 GB** (holds both the ~416 MB MySQL `datadir` and the ~567 MB `.sql` dump file).

---

## 2. Initialize MySQL 8.0.34 Community Server in the RAM Disk

1. Create `D:\RamDisk\mysql8\data`.
2. Create `D:\RamDisk\mysql8\my.ini` with the exact benchmark parameters:

```ini
[client]
port=3309
host=127.0.0.1
user=root

[mysqld]
port=3309
basedir=D:/mysql/mysql8
datadir=D:/RamDisk/mysql8/data
max_allowed_packet=999M
innodb_buffer_pool_size=500M
sql-mode="STRICT_TRANS_TABLES,NO_BACKSLASH_ESCAPES"
authentication_policy=mysql_native_password
skip-log-bin
mysqlx=0
```

3. Initialize the data directory:

```powershell
D:\mysql\mysql8\bin\mysqld.exe --defaults-file="D:\RamDisk\mysql8\my.ini" --initialize-insecure --console
```

4. Start the MySQL 8.0.34 server on port `3309`:

```powershell
D:\mysql\mysql8\bin\mysqld.exe --defaults-file="D:\RamDisk\mysql8\my.ini" --console
```

5. Set a password for `root@localhost` (optional, if your environment requires one):

```sql
ALTER USER 'root'@'localhost' IDENTIFIED WITH mysql_native_password BY 'your_password';
FLUSH PRIVILEGES;
```

---

## 3. Create the Test Database (`db1`: 4 Tables, 400,000 Rows, 46 Columns)

The test database `db1` contains **4 identical InnoDB tables** (`sample1`, `sample2`, `sample3`, `sample4`), each populated with **100,000 rows** (**400,000 rows total**, ~416 MB InnoDB data, ~567 MB `.sql` export).

Each table exercises **every major MySQL data type** (46 columns total: numeric, decimal, bit, temporal, char/varchar, text/longtext, binary/varbinary, blob/longblob, JSON, spatial geometry types, enum, and set):

```sql
CREATE DATABASE IF NOT EXISTS `db1`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

USE `db1`;

CREATE TABLE `sample1` (
  `id` int NOT NULL AUTO_INCREMENT,
  `col_tinyint` tinyint DEFAULT NULL,
  `col_smallint` smallint DEFAULT NULL,
  `col_mediumint` mediumint DEFAULT NULL,
  `col_int` int DEFAULT NULL,
  `col_bigint` bigint DEFAULT NULL,
  `col_decimal` decimal(10,2) DEFAULT NULL,
  `col_numeric` decimal(8,3) DEFAULT NULL,
  `col_float` float DEFAULT NULL,
  `col_double` double DEFAULT NULL,
  `col_bit` bit(8) DEFAULT NULL,
  `col_bool` tinyint(1) DEFAULT NULL,
  `col_real` double DEFAULT NULL,
  `col_double_precision` double DEFAULT NULL,
  `col_integer` int DEFAULT NULL,
  `col_dec` decimal(10,2) DEFAULT NULL,
  `col_fixed` decimal(8,3) DEFAULT NULL,
  `col_serial` bigint unsigned NOT NULL,
  `col_date` date DEFAULT NULL,
  `col_time` time DEFAULT NULL,
  `col_datetime` datetime DEFAULT NULL,
  `col_timestamp` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  `col_year` year DEFAULT NULL,
  `col_char` char(50) DEFAULT NULL,
  `col_varchar` varchar(255) DEFAULT NULL,
  `col_binary` binary(16) DEFAULT NULL,
  `col_varbinary` varbinary(255) DEFAULT NULL,
  `col_tinytext` tinytext,
  `col_text` text,
  `col_mediumtext` mediumtext,
  `col_longtext` longtext,
  `col_tinyblob` tinyblob,
  `col_blob` blob,
  `col_mediumblob` mediumblob,
  `col_longblob` longblob,
  `col_json` json DEFAULT NULL,
  `col_geometry` geometry DEFAULT NULL,
  `col_point` point DEFAULT NULL,
  `col_linestring` linestring DEFAULT NULL,
  `col_polygon` polygon DEFAULT NULL,
  `col_multipoint` multipoint DEFAULT NULL,
  `col_multilinestring` multilinestring DEFAULT NULL,
  `col_multipolygon` multipolygon DEFAULT NULL,
  `col_geometrycollection` geomcollection DEFAULT NULL,
  `col_enum` enum('small','medium','large') DEFAULT NULL,
  `col_set` set('red','green','blue','yellow') DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

-- Repeat identical structure for sample2, sample3, sample4 and populate 100,000 rows per table.
```

> **Note:** In the official `MySqlBackup.NET` test suite, `db1` can be generated directly using the sample database generator in `TestDebugASPNET`, or restored from a saved `db1` backup.

---

## 4. Build the Benchmark Runner (`src/`)

The benchmark runner in [`src/`](./src/) multi-targets **both `net10.0` and `net48`** in a single x64 Release project referencing `MySqlBackup.NET.MySqlConnector` v2.7.1:

```powershell
cd "src"
dotnet build MySqlBackupBenchmark\MySqlBackupBenchmark.csproj -c Release
```

This produces two native x64 Release executables:
- `src\MySqlBackupBenchmark\bin\Release\net48\MySqlBackupBenchmark.exe` (`.NET Framework 4.8`)
- `src\MySqlBackupBenchmark\bin\Release\net10.0\MySqlBackupBenchmark.exe` (`.NET 10.0`)

---

## 5. Run the Full Benchmark Suite (5 Runs Each, Middle 3 Average)

Set your MySQL password via `MYSQL_PWD` (to avoid exposing credentials in command-line history) and run [`src/run_benchmark.ps1`](./src/run_benchmark.ps1):

```powershell
$env:MYSQL_PWD = "your_password"

.\src\run_benchmark.ps1 `
    -HostName "127.0.0.1" `
    -Port 3309 `
    -User "root" `
    -Database "db1" `
    -OutputDir "D:\RamDisk\bench_out" `
    -MySqlDump80 "D:\mysql\mysql8\bin\mysqldump.exe" `
    -MySqlDump84 "C:\path\to\mysql-8.4.13\bin\mysqldump.exe" `
    -Iterations 5 `
    -MaxSqlLength 1048576 `
    -Sha256
```

### What Each Method Executes

1. **`mysqldump.exe` (8.0.34 & 8.4.13 LTS):**
   ```text
   --no-defaults --host=127.0.0.1 --port=3309 --user=root
   --single-transaction --quick --routines --triggers --events
   --default-character-set=utf8mb4 --result-file="<output>.sql" db1
   ```
   *(Password is passed via child process `MYSQL_PWD` environment variable.)*

2. **`MySqlBackup.NET` v2.7.1 (`MySqlConnector`) on `.NET Framework 4.8` & `.NET 10.0`:**
   - **Single Thread:** `ExportInfo.EnableParallelProcessing = false`
   - **Parallel:** `ExportInfo.EnableParallelProcessing = true`
   - Common export settings:
     - `ExportInfo.MaxSqlLength = 1048576` (1 MB extended `INSERT` batches)
     - `ExportInfo.GetTotalRowsMode = GetTotalRowsMethod.Skip`
     - `ExportInfo.RowsExportMode = RowsDataExportMode.Insert`
     - `ExportInfo.TextEncoding = new UTF8Encoding(false)` (UTF-8 without BOM)

### Methodology & Fairness Controls
- **5 runs per method:** For every method, the fastest and slowest runs are discarded and the **Middle 3 Average** (trimmed mean) is reported to eliminate startup/GC outliers.
- **Forced GC between runs:** `GC.Collect()` + `GC.WaitForPendingFinalizers()` runs before each timed iteration.
- **Clean output folder:** Temporary `.sql` files are deleted after each run (after optional SHA-256 verification) so the RAM Disk never fills up.
- **CSV output:** A combined summary CSV is automatically saved to `src\benchmark_results_db1.csv`.
