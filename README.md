# MySqlBackup.NET

*A versatile tool for backing up and restoring MySQL databases in C#, VB.NET, and ASP.NET.*

*Latest Release: v2.7.1 (May 11, 2026)*  
[Change Log](https://github.com/MySqlBackupNET/MySqlBackup.Net/wiki/Change-Log)

> **New Successor Project Released:** We have built a next-generation successor with a completely different architecture that speaks the MySQL wire protocol directly, bypassing ADO.NET and `.NET` object conversion to stream raw MySQL bytes straight to an I/O stream. It runs **~3x faster than `mysqldump.exe`** with constant low memory and zero third-party dependencies. Visit: [MySqlBackup.NET.RawBytes](https://github.com/MySqlBackupNET/MySqlBackup.NET.RawBytes)

---

## Overview

MySqlBackup.NET is a .NET library (DLL) designed to backup and restore MySQL databases. Compatible with multiple MySQL connectors—`MySql.Data.DLL`, `MySqlConnector.DLL`, and `Devart.Express.MySql.DLL`—it offers a programmatic alternative to tools like MySqlDump, providing greater control and flexibility in .NET environments.

Developed in C#, this library supports any .NET language (e.g., VB.NET, F#) and excels in scenarios where MySqlDump.exe or MySQL Workbench are impractical, such as web-based applications (ASP.NET) or end-user tools with simplified interfaces.

---

## Key Features

- Backup and restore MySQL databases programmatically.
- Supports all .NET languages.
- Export/import via files or `MemoryStream`.
- Conditional row exports (filter tables/rows).
- Progress reporting for export and import tasks.
- Flexible row export modes: `INSERT`, `INSERT IGNORE`, `REPLACE`, `ON DUPLICATE KEY UPDATE`, `UPDATE`.
- Ideal for ASP.NET and web service integration.

---

## Getting Started

### Installation

#### Download
Grab the latest release from: [GitHub Releases](https://github.com/MySqlBackupNET/MySqlBackup.Net/releases)

#### NuGet Packages
Install via NuGet Package Manager:

- **MySqlConnector**:  
  `PM> Install-Package MySqlBackup.NET.MySqlConnector`  
  https://www.nuget.org/packages/MySqlBackup.NET.MySqlConnector/

- **MySql.Data Connector**:  
  `PM> Install-Package MySqlBackup.NET`  
  https://www.nuget.org/packages/MySqlBackup.NET/

- **Devart Express Connector**:  
  `PM> Install-Package MySqlBackup.Net.DevartExpress`  
  https://www.nuget.org/packages/MySqlBackup.Net.DevartExpress/

#### Add to Your Project
See the detailed guide:  
[How to Add This Library into Your Project](https://github.com/MySqlBackupNET/MySqlBackup.Net/wiki/How-to-Add-This-Library-into-Your-Project)

---

### Basic Usage

Start by adding the appropriate using statement to your file:

```csharp
// For MySqlConnector.NET (MIT)
using MySqlConnector;

// For MySQL .NET Connector by Oracle
using MySql.Data.MySqlClient;

// For dotConnect for MySQL by Devart
using Devart.Data.MySql;
```

#### Backup a Database
```csharp
string constr = "server=localhost;user=root;pwd=1234;database=test1;convertzerodatetime=true;";
string filePath = @"C:\backup.sql";

using (MySqlConnection conn = new MySqlConnection(constr))
{
    using (MySqlCommand cmd = conn.CreateCommand())
    {
        using (MySqlBackup mb = new MySqlBackup(cmd))
        {
            conn.Open();
            mb.ExportToFile(filePath);
        }
    }
}
```

#### Restore a Database
```csharp
string constr = "server=localhost;user=root;pwd=1234;database=test1;convertzerodatetime=true;";
string filePath = @"C:\backup.sql";

using (MySqlConnection conn = new MySqlConnection(constr))
{
    using (MySqlCommand cmd = conn.CreateCommand())
    {
        using (MySqlBackup mb = new MySqlBackup(cmd))
        {
            conn.Open();
            mb.ImportFromFile(filePath);
        }
    }
}
```

---

## Why MySqlBackup.NET?

Unlike MySQL Workbench (developer-focused) or MySqlDump.exe (restricted in web environments), MySqlBackup.NET offers:

- **End-User Simplicity**: Preset parameters for a one-click backup experience.
- **Web Compatibility**: Runs seamlessly in ASP.NET, bypassing hosting restrictions on executables.
- **Programmatic Control**: Fine-tuned output handling within .NET.

---

## Dependencies

MySqlBackup.NET requires one of these MySQL connectors:

| Connector             | Source                                      | License       | DLLs                     |
|-----------------------|---------------------------------------------|---------------|--------------------------|
| **MySqlConnector**    | [MySqlConnector](https://mysqlconnector.net/) | MIT           | `MySqlConnector.dll`     |
| **MySql.Data**        | [MySQL Connector/Net](http://www.mysql.com/downloads/connector/net/) | GPL           | `MySql.Data.dll`         |
| **Devart Express**    | [dotConnect for MySQL](https://www.devart.com/dotconnect/mysql/)     | Custom ([FAQ](https://www.devart.com/dotconnect/mysql/licensing-faq.html)) | `Devart.Data.dll`, `Devart.Data.MySql.dll` |

---

## Compatibility

We aim for MySqlBackup.NET to achieve 100% SQL compliance, ensuring seamless compatibility with `mysqldump` and `mysql.exe` for both backup and restore operations. Version 2.6 introduces key improvements, addressing some flaws in previous version and compatibility challenges with `mysqldump`-generated files. If you encounter any incompatibilities, we welcome feedback via [GitHub Issues](https://github.com/MySqlBackupNET/MySqlBackup.Net/issues) to help us refine and uphold this goal.

---

## Configuration Tips

### Unicode Support
* Always use the default character set of `utf8mb4`, or `utf8` in older MySQL versions that do not support `utf8mb4`.
* It is recommended to use `convertzerodatetime=true` in the connection string for compatibility when handling null datetime values.

---

## Performance Benchmark

**December 2026** (400,000 rows, 4 InnoDB tables, 46 columns covering all MySQL data types, MySQL 8.0.34 on RAM Disk, Intel Core i7-4770S @ 3.10GHz, 24GB RAM, Middle 3 of 5 runs):

| Tool / Runtime / Mode | Middle 3 Avg | Throughput | Output Size | vs `mysqldump.exe` |
|---|---:|---:|---:|---:|
| **[MySqlBackup.NET.RawBytes](https://github.com/MySqlBackupNET/MySqlBackup.NET.RawBytes) (.NET 10.0)** | **3.054 s** | **219.33 MB/s** | 669.81 MB | **3.13x faster** |
| **[MySqlBackup.NET.RawBytes](https://github.com/MySqlBackupNET/MySqlBackup.NET.RawBytes) (.NET Framework 4.8)** | **3.286 s** | **203.83 MB/s** | 669.81 MB | **2.91x faster** |
| **MySqlBackup.NET v2.7.1 (.NET 10.0, Single Thread)** | **7.708 s** | **73.76 MB/s** | 568.50 MB | **1.24x faster** |
| **MySqlBackup.NET v2.7.1 (.NET 10.0, Parallel)** | **7.712 s** | **73.72 MB/s** | 568.50 MB | **1.24x faster** |
| **mysqldump.exe (v8.0.34)** | **9.571 s** | 59.24 MB/s | 566.98 MB | 1.00x (Baseline) |
| **mysqldump.exe (v8.4.13 LTS)** | **9.646 s** | 58.78 MB/s | 566.98 MB | 0.99x |
| **MySqlBackup.NET v2.7.1 (.NET Framework 4.8, Parallel)** | **12.100 s** | 46.98 MB/s | 568.50 MB | 1.26x slower |
| **MySqlBackup.NET v2.7.1 (.NET Framework 4.8, Single Thread)** | **17.540 s** | 32.41 MB/s | 568.50 MB | 1.83x slower |

On `.NET 10.0`, MySqlBackup.NET v2.7.1 (`MySqlConnector`) now outperforms native `mysqldump.exe` by ~24%, while the new [MySqlBackup.NET.RawBytes](https://github.com/MySqlBackupNET/MySqlBackup.NET.RawBytes) project reaches ~3x `mysqldump.exe` speed on both `.NET 10.0` and `.NET Framework 4.8`. Full details: [Performance Benchmark Wiki](https://github.com/MySqlBackupNET/MySqlBackup.Net/wiki/Performance-Benchmark-(MySqlBackup.NET,-MySqlDump,-MySQL.EXE)).

---

## License

MySqlBackup.NET is released under [The Unlicense](https://github.com/MySqlBackupNET/MySqlBackup.Net/blob/master/LICENSE), making it free for any use.

---

Explore more on [GitHub](https://github.com/MySqlBackupNET/MySqlBackup.Net)!

You're welcome! and don't forget to check out the new project ;) [MySqlBackup.NET.RawBytes](https://github.com/MySqlBackupNET/MySqlBackup.NET.RawBytes)
