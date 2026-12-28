# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

<!--
Please ADD ALL Changes to the UNRELEASED SECTION and not a specific release
-->

## [Unreleased]
### Security
### Added
### Fixed
### Changed
- Dependencies - Updated Meziantou.Analyzer to 3.0.362
- Split long method in DatabaseSyntaxReceiver and removed MA0051 suppression
- Removed S3267 suppression in EnumerableExtensions by simplifying the loop with LINQ
- Removed RCS1231 suppression in DatabaseSyntaxReceiver by fixing the root cause
- Removed CSE007 suppression in AccountIdListMapper by fixing DataTable disposal handling
- Transient-exception logging tests now assert the logged entry - #213
### Deprecated
### Removed
- Unconsumed Migrations/Pgsql packages, unwired validators and public helpers - #199
### Deployment Changes

<!--
Releases that have at least been deployed to staging, BUT NOT necessarily released to live.  Changes should be moved from [Unreleased] into here as they are merged into the appropriate release branch
-->

## [1.2.251] - 2026-12-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.175.2775
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.159.2045
- Dependencies - Updated Meziantou.Analyzer to 3.0.357
- Dependencies - Updated Microsoft.CodeAnalysis.Analyzers to 5.13.0
- Dependencies - Updated PolySharp to 1.17.1
- Dependencies - Updated Roslynator.Analyzers to 5.1.0
- Dependencies - Updated System.Security.Cryptography.Pkcs to 11.0.1
- Dependencies - Updated Credfeto.SourceGeneration.Helpers to 0.0.9.643
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.8.3147
- Dependencies - Updated FunFair.Test to 6.4.8.3147
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.33.2891

## [1.2.250] - 2026-12-15
### Security
- Pinned Microsoft.Bcl.Cryptography to 10.0.16 to fix GHSA-jhxf-6qff-p2jg (NU1903)
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.173.2738
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.13.4
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.156.2005
- Dependencies - Updated Meziantou.Analyzer to 3.0.347
- BREAKING: BaseDatabase retries now use a Polly v8 ResiliencePipeline (Polly.Core), not Polly v7
- BREAKING: Retries back off exponentially from 2 seconds with jitter; the first retry now waits
- BREAKING: LogAndDispatchTransientExceptions takes a string operation name instead of Polly.Context
- BREAKING: Added protected BaseDatabase(TimeProvider) constructor; package depends on Polly.Core
### Removed
- RetryDelayCalculator public static helper (replaced by the Polly v8 retry pipeline)

## [1.2.249] - 2026-12-09
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.172.2720
- Dependencies - Updated Meziantou.Analyzer to 3.0.346
- SDK - Updated DotNet SDK to 11.0.101

## [1.2.248] - 2026-12-08
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.155.1981

## [1.2.247] - 2026-12-05
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 10.38.0.16364
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.154.1946
- Dependencies - Updated xunit.analyzers to 2.4.0
- Dependencies - Updated xunit.v3 to 4.0.4
- Dependencies - Updated Credfeto.Enumeration to 1.2.171.2685

## [1.2.246] - 2026-12-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.170.2667

## [1.2.245] - 2026-12-03
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.153.1931

## [1.2.244] - 2026-12-01
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.152.1921
- Dependencies - Updated Meziantou.Analyzer to 3.0.344
- Dependencies - Updated Credfeto.Enumeration to 1.2.169.2661

## [1.2.243] - 2026-11-30
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.168.2647
- Dependencies - Updated Meziantou.Analyzer to 3.0.343

## [1.2.242] - 2026-11-29
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.151.1912

## [1.2.241] - 2026-11-28
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.167.2641

## [1.2.240] - 2026-11-27
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.166.2629
- Dependencies - Updated Microsoft.Data.SqlClient to 8.0.0
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.150.1907

## [1.2.239] - 2026-11-26
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.149.1891

## [1.2.238] - 2026-11-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.165.2617

## [1.2.237] - 2026-11-24
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.148.1882

## [1.2.236] - 2026-11-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.164.2610
- Dependencies - Updated Meziantou.Analyzer to 3.0.342

## [1.2.235] - 2026-11-22
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.147.1876

## [1.2.234] - 2026-11-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.163.2606
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.32.2718

## [1.2.233] - 2026-11-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.162.2599
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.146.1868
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.31.2712
- Dependencies - Updated SonarAnalyzer.CSharp to 10.37.0.15768
- Dependencies - Updated Npgsql to 11.0.0

## [1.2.232] - 2026-11-17
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.144.1853

## [1.2.231] - 2026-11-17
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.160.2579
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.29.2704

## [1.2.230] - 2026-11-16
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.143.1843
- Dependencies - Updated Meziantou.Analyzer to 3.0.341

## [1.2.229] - 2026-11-15
### Changed
- Dependencies - Updated Meziantou.Analyzer to 3.0.340
- Dependencies - Updated Microsoft.CodeAnalysis.Analyzers to 5.12.0
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 5.12.0
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 2.2.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.36.0.15337
- Dependencies - Updated xunit.analyzers to 2.3.0
- Dependencies - Updated xunit.v3 to 4.0.3
- Dependencies - Updated Microsoft.Data.SqlClient to 7.1.2
- Dependencies - Updated Polly to 8.9.1
- Dependencies - Updated Credfeto.Enumeration to 1.2.159.2554
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.28.2699

## [1.2.228] - 2026-11-14
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.158.2511
- Target .NET 11 with runtime-async enabled for all non-netstandard projects
- Removed Microsoft.Extensions.Options package references from the Pgsql and SqlServer packages
- Build - netstandard2.0 facade removal also applies to net11.0; benchmarks run in-process
- SDK - Updated DotNet SDK to 11.0.100

## [1.2.227] - 2026-11-04
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.142.1766

## [1.2.226] - 2026-11-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.157.2500
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.24.2629

## [1.2.225] - 2026-11-01
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.156.2472
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.141.1746
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.23.2624
- Dependencies - Updated Meziantou.Analyzer to 3.0.320

## [1.2.224] - 2026-10-30
### Changed
- Both source generators now use the shared CodeBuilder from Credfeto.SourceGeneration.Helpers
- Dependencies - Updated Credfeto.Enumeration to 1.2.154.2267
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.138.1557
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.13
- Dependencies - Updated Roslynator.Analyzers to 5.0.1
- Dependencies - Updated SonarAnalyzer.CSharp to 10.35.0.4138
- Dependencies - Updated FluentValidation to 12.2.0
- Dependencies - Updated xunit.analyzers to 2.2.0
- SDK - Updated DotNet SDK to 10.0.403
- Dependencies - Updated xunit.v3 to 4.0.2
- Dependencies - Updated xunit.analyzers to 2.2.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.20.2501
- Dependencies - Updated Meziantou.Analyzer to 3.0.317
- Dependencies - Updated Nullable.Extended.Analyzer to 1.19.0
- Dependencies - Updated FunFair.Test to 6.4.7.2960
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.7.2960
- Dependencies - Updated Microsoft.Extensions to 10.0.14
- Dependencies - Updated Polly to 8.9.0

## [1.2.223] - 2026-10-25
### Fixed
- Fixed build configuration failures (#189): portable path separators and consistent generator switch

## [1.2.222] - 2026-10-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.154.2267
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.138.1557
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.13
- Dependencies - Updated Nullable.Extended.Analyzer to 1.16.6891
- Dependencies - Updated Roslynator.Analyzers to 5.0.1
- Dependencies - Updated SonarAnalyzer.CSharp to 10.35.0.4138
- Dependencies - Updated FluentValidation to 12.2.0
- Dependencies - Updated FunFair.Test to 6.4.6.2749
- Dependencies - Updated Microsoft.Data.SqlClient to 7.1.1
- Dependencies - Updated Microsoft.Extensions to 10.0.12
- Dependencies - Updated Polly to 8.8.0
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.12.1
- Dependencies - Updated Meziantou.Analyzer to 3.0.303
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.19.2499

## [1.2.221] - 2026-10-04
### Fixed
- Fixed a Microsoft.CodeAnalysis.CSharp version conflict (CS0433/CS1705) in generator test projects
- Fixed CS0433/build-check failures from FunFair.Test.Common 6.4.0.2617; tests use xunit.v3.aot.mtp-v2
- Fixed a new MA0002 finding surfaced by the Meziantou.Analyzer 3.0.177 upgrade
- Fixed CS0433 ValueTask ambiguity in generator test/benchmark projects by excluding the facade
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.152.2216
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.136.1515
- Dependencies - Updated CSharpIsNullAnalyzer to 0.2.19
- Dependencies - Updated Microsoft.CodeAnalysis.Analyzers to 5.9.0
- Dependencies - Updated Roslynator.Analyzers to 5.0.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.33.0.1635
- Dependencies - Updated xunit.analyzers to 2.0.0
- Dependencies - Updated xunit.v3 to 4.0.0
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.0.2617
- Dependencies - Updated Microsoft.Extensions to 10.0.11
- Dependencies - Updated NSubstitute to 6.2.0
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 5.9.0
- Dependencies - Updated FunFair.Test to 6.4.0.2617
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.13.2323
- Dependencies - Updated Meziantou.Analyzer to 3.0.177
- SDK - Updated DotNet SDK to 10.0.401

## [1.2.220] - 2026-08-20
### Added
- AOT-friendly migration runner, PostgreSQL/SQL Server providers and a migration source generator
### Changed
- Dropped net9.0 support: projects now target net10.0 only
- SDK - Updated DotNet SDK to 10.0.400

## [1.2.219] - 2026-07-18
### Fixed
- Fixed build after Credfeto.Enumeration 1.2.151.2192 update by polyfilling DoesNotReturnAttribute
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.151.2192

## [1.2.218] - 2026-07-15
### Fixed
- Removed InternalsVisibleTo from Credfeto.Database.Source.Generation.Example to satisfy FFS0051
### Changed
- Dependencies - Updated Meziantou.Analyzer to 3.0.122
- Dependencies - Updated Microsoft.CodeAnalysis.Analyzers to 5.6.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.29.0.143774
- Dependencies - Updated FunFair.Test to 6.3.4.2441
- Dependencies - Updated FunFair.Test.Source.Generator to 6.3.4.2441
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.7.2152
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 5.6.0 for FunFair.CodeAnalysis 7.2.7.2152
- SDK - Updated DotNet SDK to 10.0.302
- Increased analyzer severity to error for FFS0040, FFS0042, MA0026 and S125

## [1.2.217] - 2026-07-05
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.149.2059
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.4.2117
- Dependencies - Updated Meziantou.Analyzer to 3.0.117
- Dependencies - Updated FunFair.Test to 6.3.3.2407
- Dependencies - Updated FunFair.Test.Source.Generator to 6.3.3.2407

## [1.2.216] - 2026-07-01
### Fixed
- BenchmarksShouldRemainWithinAllocationBudget failure from a Microsoft.CodeAnalysis version conflict
- Test compilation errors from FunFair.Test.Common 6.3.1.2342 namespace moves
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.131.1336
- Dependencies - Updated FunFair.Test.Common to 6.3.1.2342
- Dependencies - Updated FunFair.Test.Source.Generator to 6.3.1.2342
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.2.2066
- Dependencies - Updated Meziantou.Analyzer to 3.0.114
- Dependencies - Updated Microsoft.Data.SqlClient to 7.0.2

## [1.2.215] - 2026-06-24
### Added
- Credfeto.Database.Source.Generation.Example: Added Table-Valued Parameter (TVP) examples (#157)
- Credfeto.Database.Source.Generation.Example.Tests: Added tests for AccountId and TVP mapping (#157)
- Credfeto.Database.Source.Generation.Tests: Added generator tests for TVP code generation (#157)
### Fixed
- Credfeto.Database.Source.Generation.Benchmark.Tests: Restored 5.3.0 Roslyn override, fixing CS0433
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.148.2012
- Dependencies - Updated Meziantou.Analyzer to 3.0.109
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.7.23

## [1.2.214] - 2026-06-19
### Changed
- Dependencies - Updated Meziantou.Analyzer to 3.0.104
- Dependencies - Updated Credfeto.Enumeration to 1.2.147.2001
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.130.1322

## [1.2.213] - 2026-06-18
### Added
- Increased Credfeto.Database.Pgsql unit test coverage to 100% branch coverage
- Credfeto.Database.Source.Generation.Example: Added unit test project with 100% coverage
- Credfeto.Database.Interfaces.Tests: Added unit test project to increase coverage to 100%
- Credfeto.Database.Source.Generation.Tests: Added tests for table functions and stored procedures
### Fixed
- Credfeto.Database.Source.Generation.Benchmark.Tests: Fix Roslyn version conflict by pinning 5.3.0
### Changed
- Credfeto.Database.Source.Generation: Removed unreachable dead code to reach 100% line coverage
- Dependencies - Updated Credfeto.Enumeration to 1.2.146.1978
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.129.1310

## [1.2.212] - 2026-06-15
### Added
- Unit tests for Credfeto.Database to achieve 100% code coverage (#131)
### Fixed
- Fix BenchmarkDotNet test failure caused by conflicting Microsoft.CodeAnalysis versions (#140)
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.145.1962
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.127.1265
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.1.2035
- Dependencies - Updated Meziantou.Analyzer to 3.0.102
- Dependencies - Updated Microsoft.Extensions to 10.0.9
- Dependencies - Updated Polly to 8.7.0
- Updated FunFair.CodeAnalysis to 7.2.1.2035 - removed InternalsVisibleTo; use StringComparer.Equals

## [1.2.211] - 2026-06-11
### Changed
- SDK - Updated DotNet SDK to 10.0.301

## [1.2.210] - 2026-06-08
### Added
- BenchmarkDotNet performance benchmark project for the database source code generator
- Add usage examples to README covering model, mapper, and SqlObjectMap attribute patterns (#12)
- Unit tests for Credfeto.Database.Source.Generation to achieve 100% code coverage (#130)
- Unit tests for Credfeto.Database.SqlServer to achieve 100% code coverage (#132)
### Fixed
- Fixed SQLFLUFF LT02 indentation violations in pgsql.schema.sql
- Fix S125 commented-out code violations in DatabaseCodeGeneratorWarningTests (#139)
- Fix BenchmarkDotNet CodeAnalysis version mismatch in benchmark tests (#140)
- Fixed CI failures for Dependabot PRs: added missing checkouts and guards on secret-dependent steps
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.144.1906
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.0.1978
- Dependencies - Updated Meziantou.Analyzer to 3.0.98
- Dependencies - Updated SonarAnalyzer.CSharp to 10.27.0.140913
- Dependencies - Updated FunFair.Test.Common to 6.2.25.2243
- Dependencies - Updated FunFair.Test.Source.Generator to 6.2.25.2243
- Dependencies - Updated Microsoft.Extensions to 10.0.8
- Dependencies - Updated Npgsql to 10.0.3

## [1.2.209] - 2026-05-21
### Fixed
- DateTimeOffset columns now extracted via direct cast rather than Convert.ToDateTime
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.125.1199
- Dependencies - Updated Meziantou.Analyzer to 3.0.85

## [1.2.208] - 2026-05-13
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.142.1836
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.124.1183
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.42.1940
- Dependencies - Updated Meziantou.Analyzer to 3.0.74
- Dependencies - Updated SonarAnalyzer.CSharp to 10.25.0.139117
- Dependencies - Updated FunFair.Test.Common to 6.2.23.2204
- Dependencies - Updated FunFair.Test.Source.Generator to 6.2.23.2204

## [1.2.207] - 2026-04-30
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.141.1822
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.123.1157
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.39.1841
- Dependencies - Updated Meziantou.Analyzer to 3.0.54
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 2.0.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.24.0.138807
- Dependencies - Updated Microsoft.Data.SqlClient to 7.0.1
- Dependencies - Updated Microsoft.Extensions to 10.0.7

## [1.2.206] - 2026-04-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.140.1751
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.121.1094
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 5.3.0
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 1.11.1
- Dependencies - Updated SonarAnalyzer.CSharp to 10.23.0.137933
- Dependencies - Updated FunFair.Test.Common to 6.2.19.2017
- Dependencies - Updated FunFair.Test.Source.Generator to 6.2.19.2017
- Dependencies - Updated Microsoft.Data.SqlClient to 7.0.0
- Dependencies - Updated Npgsql to 10.0.2
- Dependencies - Updated Polly to 8.6.6
- Dependencies - Updated Meziantou.Analyzer to 3.0.50
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 2.0.0
- Dependencies - Updated Microsoft.Extensions to 10.0.6

## [1.2.205] - 2026-03-13
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.2.17.1982
- Dependencies - Updated FunFair.Test.Source.Generator to 6.2.17.1982
- SDK - Updated DotNet SDK to 10.0.200

## [1.2.204] - 2026-03-02
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.137.1722
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.120.1088
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.33.1711

## [1.2.203] - 2026-02-22
### Changed
- Dependencies - Updated AsyncFixer to 2.1.0
- Dependencies - Updated Credfeto.Enumeration to 1.2.135.1701
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.119.1070
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.32.1699
- Dependencies - Updated Meziantou.Analyzer to 2.0.299
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.5
- Dependencies - Updated Roslynator.Analyzers to 4.15.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.19.0.132793
- Dependencies - Updated xunit.analyzers to 1.27.0
- Dependencies - Updated xunit.v3 to 3.2.2
- Dependencies - Updated FluentValidation to 12.1.1
- Dependencies - Updated FunFair.Test.Common to 6.2.16.1963
- Dependencies - Updated FunFair.Test.Source.Generator to 6.2.16.1963
- Dependencies - Updated Microsoft.Data.SqlClient to 6.1.4
- Dependencies - Updated Microsoft.Extensions to 10.0.3
- Dependencies - Updated Npgsql to 10.0.1
- Dependencies - Updated Polly to 8.6.5
- SDK - Updated DotNet SDK to 10.0.103

## [1.2.202] - 2026-01-20
### Changed
- SDK - Updated DotNet SDK to 10.0.102

## [1.2.201] - 2025-12-16
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.132.1532
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.117.912
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 5.0.0
- Dependencies - Updated FunFair.Test.Common to 6.2.8.1869
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.27.1625
- Dependencies - Updated Meziantou.Analyzer to 2.0.254
- SDK - Updated DotNet SDK to 10.0.101

## [1.2.200] - 2025-11-21
### Changed
- Dotnet 10
- SDK - Updated DotNet SDK to 10.0.100
- Dependencies - Updated Credfeto.Enumeration to 1.2.131.1523
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.116.900
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.26.1607
- Dependencies - Updated Meziantou.Analyzer to 2.0.253
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.3
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.9.1
- Dependencies - Updated Roslynator.Analyzers to 4.14.1
- Dependencies - Updated FluentValidation to 12.1.0
- Dependencies - Updated FunFair.Test.Common to 6.2.5.1856
- Dependencies - Updated Microsoft.Data.SqlClient to 6.1.3
- Dependencies - Updated Microsoft.Extensions to 10.0.0
- Dependencies - Updated Npgsql to 9.0.4
- Dependencies - Updated Polly to 8.6.4

## [1.2.199] - 2025-09-11
### Changed
- SDK - Updated DotNet SDK to 9.0.305

## [1.2.198] - 2025-08-12
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.113.784
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.21.1364
- Dependencies - Updated FunFair.Test.Common to 6.1.285.1620

## [1.2.197] - 2025-08-11
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.1.284.1617
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.112.779
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.20.1362
- Dependencies - Updated Credfeto.Enumeration to 1.2.127.1366

## [1.2.196] - 2025-08-10
### Changed
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.7.0
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.111.775
- Dependencies - Updated FunFair.Test.Common to 6.1.283.1612
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.19.1359

## [1.2.195] - 2025-08-09
### Changed
- SDK - Updated DotNet SDK to 9.0.304
- Dependencies - Updated FunFair.Test.Common to 6.1.282.1603
- Dependencies - Updated Credfeto.Enumeration to 1.2.125.1355
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.18.1350

## [1.2.194] - 2025-08-08
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.123.1345
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.16.1341
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.110.765
- Dependencies - Updated Meziantou.Analyzer to 2.0.212

## [1.2.193] - 2025-08-07
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.15.1339
- Dependencies - Updated FunFair.Test.Common to 6.1.281.1593
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.109.760

## [1.2.192] - 2025-08-07
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.122.1340
- Dependencies - Updated Meziantou.Analyzer to 2.0.211

## [1.2.191] - 2025-08-07
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.108.756
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.14.1336

## [1.2.190] - 2025-08-06
### Changed
- SDK - Updated DotNet SDK to 9.0.303
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.13.1330
- Dependencies - Updated Meziantou.Analyzer to 2.0.210
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.0
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 1.6.4
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.6.4
- Dependencies - Updated Roslynator.Analyzers to 4.14.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.15.0.120848
- Dependencies - Updated xunit.analyzers to 1.23.0
- Dependencies - Updated FunFair.Test.Common to 6.1.280.1580
- Dependencies - Updated Microsoft.Extensions to 9.0.8
- Dependencies - Updated Polly to 8.6.2
- Dependencies - Updated Credfeto.Enumeration to 1.2.121.1337

## [1.2.189] - 2025-06-24
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.107.685
- Dependencies - Updated FunFair.Test.Common to 6.1.274.1486

## [1.2.188] - 2025-06-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.119.1263
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.6.1242

## [1.2.187] - 2025-06-22
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.5.1240
- Dependencies - Updated FunFair.Test.Common to 6.1.273.1481
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.106.680

## [1.2.186] - 2025-06-22
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.118.1259

## [1.2.185] - 2025-06-22
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.4.1237
- Dependencies - Updated FunFair.Test.Common to 6.1.272.1478
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.105.676

## [1.2.184] - 2025-06-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.117.1255

## [1.2.183] - 2025-06-21
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.104.674

## [1.2.182] - 2025-06-20
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.116.1247
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.3.1234
- Dependencies - Updated FunFair.Test.Common to 6.1.271.1475

## [1.2.181] - 2025-06-19
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.2.1228
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.103.663

## [1.2.180] - 2025-06-19
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.115.1242

## [1.2.179] - 2025-06-18
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.102.657
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.1.1215
- Dependencies - Updated SonarAnalyzer.CSharp to 10.12.0.118525
- Dependencies - Updated FunFair.Test.Common to 6.1.269.1462

## [1.2.178] - 2025-06-17
### Changed
- Dependencies - Updated Polly to 8.6.1
- Dependencies - Updated Credfeto.Enumeration to 1.2.114.1235

## [1.2.177] - 2025-06-16
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.101.652
- Dependencies - Updated Meziantou.Analyzer to 2.0.202

## [1.2.176] - 2025-06-13
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.113.1231

## [1.2.175] - 2025-06-13
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.100.650

## [1.2.174] - 2025-06-12
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.99.647
- SDK - Updated DotNet SDK to 9.0.301
- Dependencies - Updated Credfeto.Enumeration to 1.2.112.1229

## [1.2.173] - 2025-06-12
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.111.1223

## [1.2.172] - 2025-06-11
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.98.642

## [1.2.171] - 2025-06-10
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.97.634
- Dependencies - Updated Polly to 8.6.0
- Dependencies - Updated Credfeto.Enumeration to 1.2.110.1215
- Dependencies - Updated Microsoft.Extensions to 9.0.6

## [1.2.170] - 2025-06-10
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.109.1213

## [1.2.169] - 2025-06-09
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.96.632

## [1.2.168] - 2025-06-09
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.108.1210

## [1.2.167] - 2025-06-09
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.95.630

## [1.2.166] - 2025-06-08
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.107.1208

## [1.2.165] - 2025-06-08
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.94.628

## [1.2.164] - 2025-06-08
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.106.1206

## [1.2.163] - 2025-06-07
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.93.624
- Dependencies - Updated xunit.analyzers to 1.22.0
- Dependencies - Updated xunit.v3 to 2.0.3

## [1.2.162] - 2025-06-07
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.105.1202

## [1.2.161] - 2025-06-06
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.92.617
- Dependencies - Updated SonarAnalyzer.CSharp to 10.11.0.117924

## [1.2.160] - 2025-06-05
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.104.1195

## [1.2.159] - 2025-06-05
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.91.615

## [1.2.158] - 2025-06-04
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.103.1193

## [1.2.157] - 2025-06-04
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.90.612

## [1.2.156] - 2025-06-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.102.1190

## [1.2.155] - 2025-06-03
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.89.610

## [1.2.154] - 2025-06-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.101.1187

## [1.2.153] - 2025-06-02
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.88.603

## [1.2.152] - 2025-06-01
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.100.1181

## [1.2.151] - 2025-06-01
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.87.601

## [1.2.150] - 2025-05-31
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.99.1179

## [1.2.149] - 2025-05-31
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.86.599

## [1.2.148] - 2025-05-31
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.98.1177

## [1.2.147] - 2025-05-30
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.85.597

## [1.2.146] - 2025-05-30
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.97.1173

## [1.2.145] - 2025-05-29
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.84.593

## [1.2.144] - 2025-05-29
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.96.1171

## [1.2.143] - 2025-05-28
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.83.591

## [1.2.142] - 2025-05-28
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.95.1168

## [1.2.141] - 2025-05-27
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.82.588

## [1.2.140] - 2025-05-27
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.94.1165

## [1.2.139] - 2025-05-26
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.81.585

## [1.2.138] - 2025-05-26
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.93.1163

## [1.2.137] - 2025-05-26
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.80.583

## [1.2.136] - 2025-05-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.92.1161

## [1.2.135] - 2025-05-25
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.79.581

## [1.2.134] - 2025-05-24
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.91.1159

## [1.2.133] - 2025-05-24
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.78.579

## [1.2.132] - 2025-05-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.90.1157

## [1.2.131] - 2025-05-23
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.77.577

## [1.2.130] - 2025-05-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.89.1151

## [1.2.129] - 2025-05-22
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.76.571

## [1.2.128] - 2025-05-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.88.1149

## [1.2.127] - 2025-05-21
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.75.564

## [1.2.126] - 2025-05-20
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.87.1134
- Dependencies - Updated SonarAnalyzer.CSharp to 10.10.0.116381

## [1.2.125] - 2025-05-19
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.74.557

## [1.2.124] - 2025-05-18
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.86.1132

## [1.2.123] - 2025-05-18
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.85.1130
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.73.555

## [1.2.122] - 2025-05-17
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.72.553

## [1.2.121] - 2025-05-17
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.84.1127
- Dependencies - Updated Microsoft.Sbom.Targets to 4.0.3

## [1.2.120] - 2025-05-16
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.71.550

## [1.2.119] - 2025-05-16
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.83.1123
- Dependencies - Updated Microsoft.CodeAnalysis.Analyzers to 4.14.0
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 4.14.0

## [1.2.118] - 2025-05-15
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.82.1120
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.70.545

## [1.2.117] - 2025-05-14
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.0.1124
- Dependencies - Updated Microsoft.Sbom.Targets to 4.0.2
- Dependencies - Updated Microsoft.Extensions to 9.0.5
- SDK - Updated DotNet SDK to 9.0.300
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.14.15

## [1.2.116] - 2025-05-05
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6581
- Dependencies - Updated SonarAnalyzer.CSharp to 10.9.0.115408
- Dependencies - Updated Meziantou.Analyzer to 2.0.201
- Dependencies - Updated xunit.v3 to 2.0.2
- Dependencies - Updated FluentValidation to 12.0.0

## [1.2.115] - 2025-04-28
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.81.1087

## [1.2.114] - 2025-04-28
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.68.513

## [1.2.113] - 2025-04-27
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.80.1084

## [1.2.112] - 2025-04-26
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.199
- Dependencies - Updated Microsoft.Data.SqlClient to 6.0.2
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.67.507

## [1.2.111] - 2025-04-25
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.198
- Dependencies - Updated Credfeto.Enumeration to 1.2.79.1071
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.66.501

## [1.2.110] - 2025-04-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.78.1065
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.65.495

## [1.2.109] - 2025-04-24
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.77.1054
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.64.491
- Dependencies - Updated CSharpier.MSBuild to 1.0.0

## [1.2.108] - 2025-04-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.76.1049
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.62.480
- Dependencies - Updated Meziantou.Analyzer to 2.0.197

## [1.2.107] - 2025-04-19
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.75.1045
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.61.476
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.79.1041
- Dependencies - Updated FunFair.Test.Common to 6.1.268.1269

## [1.2.106] - 2025-04-16
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.78.1039
- Dependencies - Updated Credfeto.Enumeration to 1.2.74.1041
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.60.472

## [1.2.105] - 2025-04-12
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.57.416
- SDK - Updated DotNet SDK to 9.0.203
- Dependencies - Updated Credfeto.Enumeration to 1.2.72.1035
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.76.1027
- Dependencies - Updated Meziantou.Analyzer to 2.0.196
- Dependencies - Updated SonarAnalyzer.CSharp to 10.8.0.113526
- Dependencies - Updated xunit.analyzers to 1.21.0
- Dependencies - Updated xunit.v3 to 2.0.1
- Dependencies - Updated FunFair.Test.Common to 6.1.267.1259
- Dependencies - Updated Microsoft.Extensions to 9.0.4

## [1.2.104] - 2025-03-23
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.56.380
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.13.61
- Dependencies - Updated Microsoft.Extensions to 9.0.3
- Dependencies - Updated Credfeto.Enumeration to 1.2.70.976
- Dependencies - Updated Meziantou.Analyzer to 2.0.189
- SDK - Updated DotNet SDK to 9.0.202
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.73.978
- Dependencies - Updated FunFair.Test.Common to 6.1.264.1201

## [1.2.100] - 2025-03-05
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.68.928
- Dependencies - Updated Meziantou.Analyzer to 2.0.188
- Dependencies - Updated Roslynator.Analyzers to 4.13.1
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.55.367
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 4.13.0
- Dependencies - Updated Npgsql to 9.0.3
- Dependencies - Updated SonarAnalyzer.CSharp to 10.7.0.110445
- Dependencies - Updated FunFair.Test.Common to 6.1.261.1171
- Dependencies - Updated Credfeto.Enumeration to 1.2.67.955

## [1.2.98] - 2025-02-14
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.66.909
- Dependencies - Updated Microsoft.Sbom.Targets to 3.1.0
- Dependencies - Updated Polly to 8.5.2
- Dependencies - Updated xunit.analyzers to 1.20.0
- Dependencies - Updated xunit.runner.visualstudio to 3.0.2
- Dependencies - Updated FunFair.Test.Common to 6.1.257.1137
- SDK - Updated DotNet SDK to 9.0.200
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.67.921
- Dependencies - Updated Meziantou.Analyzer to 2.0.187
- Dependencies - Updated Roslynator.Analyzers to 4.13.0
- Dependencies - Updated Microsoft.Extensions to 9.0.2
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.13.0
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.54.350

## [1.2.97] - 2025-02-03
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.52.332

## [1.2.96] - 2025-02-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.65.902
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.66.900
- Dependencies - Updated FunFair.Test.Common to 6.1.255.1124

## [1.2.95] - 2025-02-01
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.12.11
- Dependencies - Updated SonarAnalyzer.CSharp to 10.6.0.109712
- Dependencies - Updated FunFair.Test.Common to 6.1.254.1118
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.65.898
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.51.325

## [1.2.94] - 2025-01-28
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.64.889

## [1.2.93] - 2025-01-27
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.63.887
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.50.312

## [1.2.92] - 2025-01-26
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.62.883
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.64.879
- Dependencies - Updated FunFair.Test.Common to 6.1.253.1102
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.49.309

## [1.2.91] - 2025-01-26
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.61.881
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.48.307

## [1.2.90] - 2025-01-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.60.877
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.47.303
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.63.876
- Dependencies - Updated FunFair.Test.Common to 6.1.252.1099

## [1.2.89] - 2025-01-24
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.1.250.1092
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.61.870
- Dependencies - Updated Credfeto.Enumeration to 1.2.59.872
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.46.298
- Dependencies - Updated Microsoft.Data.SqlClient to 6.0.1

## [1.2.88] - 2025-01-23
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.59.864
- Dependencies - Updated FunFair.Test.Common to 6.1.249.1087
- Dependencies - Updated Credfeto.Enumeration to 1.2.58.866
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.45.292

## [1.2.87] - 2025-01-22
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.57.857
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.44.283
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.58.861
- Dependencies - Updated FunFair.Test.Common to 6.1.248.1085

## [1.2.86] - 2025-01-20
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.55.854
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.43.281

## [1.2.85] - 2025-01-20
### Changed
- Dependencies - Updated xunit.analyzers to 1.19.0
- Dependencies - Updated xunit.runner.visualstudio to 3.0.1
- Dependencies - Updated Meziantou.Analyzer to 2.0.186
- Dependencies - Updated SonarAnalyzer.CSharp to 10.5.0.109200
- SDK - Updated DotNet SDK to 9.0.102
- Dependencies - Updated Microsoft.Data.SqlClient to 6.0.0
- Dependencies - Updated Microsoft.Extensions to 9.0.1
- Dependencies - Updated Polly to 8.5.1
- Dependencies - Updated Credfeto.Enumeration to 1.2.54.847
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.57.858
- Dependencies - Updated FunFair.Test.Common to 6.1.247.1082
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.42.276

## [1.2.81] - 2025-01-09
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.41.250

## [1.2.80] - 2025-01-09
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.52.820
- Dependencies - Updated Meziantou.Analyzer to 2.0.185
- Dependencies - Updated xunit to 2.9.3

## [1.2.79] - 2025-01-08
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.40.246

## [1.2.78] - 2025-01-08
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.51.818

## [1.2.77] - 2025-01-07
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.39.244

## [1.2.76] - 2025-01-07
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.50.814
- Dependencies - Updated Microsoft.Sbom.Targets to 3.0.1
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.53.833

## [1.2.75] - 2025-01-05
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.38.239

## [1.2.74] - 2025-01-05
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.49.812

## [1.2.73] - 2025-01-05
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.37.237

## [1.2.72] - 2025-01-04
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.48.810

## [1.2.71] - 2025-01-04
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.36.235

## [1.2.70] - 2025-01-04
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.47.806

## [1.2.69] - 2025-01-03
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.35.231

## [1.2.68] - 2025-01-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.46.804

## [1.2.67] - 2025-01-02
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.34.227
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.52.823
- Dependencies - Updated FunFair.Test.Common to 6.1.242.1044

## [1.2.66] - 2025-01-02
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.45.800

## [1.2.65] - 2025-01-02
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.33.225

## [1.2.63] - 2025-01-01
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.184
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6495
- Dependencies - Updated Credfeto.Enumeration to 1.2.44.798

## [1.2.62] - 2024-12-18
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.43.772
- Dependencies - Updated Roslynator.Analyzers to 4.12.10
- Dependencies - Updated xunit.analyzers to 1.18.0
- Dependencies - Updated xunit.runner.visualstudio to 3.0.0
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.32.207
- Dependencies - Updated FunFair.Test.Common to 6.1.241.1032
- Dependencies - Updated SonarAnalyzer.CSharp to 10.4.0.108396

## [1.2.61] - 2024-12-17
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.28.176
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 4.12.0
- Dependencies - Updated Npgsql to 9.0.2
- SDK - Updated DotNet SDK to 9.0.101

## [1.2.60] - 2024-12-04
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.40.746

## [1.2.59] - 2024-12-03
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.27.174

## [1.2.58] - 2024-12-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.39.744

## [1.2.57] - 2024-12-02
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.26.172

## [1.2.56] - 2024-12-02
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.38.742

## [1.2.55] - 2024-12-02
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.25.170

## [1.2.54] - 2024-12-01
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.37.740

## [1.2.53] - 2024-12-01
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.24.168

## [1.2.52] - 2024-11-30
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.36.738

## [1.2.51] - 2024-11-30
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.23.166

## [1.2.50] - 2024-11-29
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.35.736

## [1.2.49] - 2024-11-29
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.22.164

## [1.2.48] - 2024-11-29
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.34.734

## [1.2.47] - 2024-11-28
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.21.162

## [1.2.46] - 2024-11-28
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.33.729
- Dependencies - Updated Meziantou.Analyzer to 2.0.182

## [1.2.45] - 2024-11-27
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.20.155
- Dependencies - Updated SonarAnalyzer.CSharp to 10.3.0.106239

## [1.2.44] - 2024-11-26
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.32.723
- Dependencies - Updated Meziantou.Analyzer to 2.0.181

## [1.2.43] - 2024-11-25
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.19.151

## [1.2.42] - 2024-11-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.31.720

## [1.2.41] - 2024-11-24
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.18.148

## [1.2.40] - 2024-11-24
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.30.718

## [1.2.39] - 2024-11-24
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.17.146

## [1.2.38] - 2024-11-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.29.716

## [1.2.37] - 2024-11-23
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.16.144

## [1.2.36] - 2024-11-22
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.28.714
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.15.141
- Dependencies - Updated Meziantou.Analyzer to 2.0.180
- Dependencies - Updated FluentValidation to 11.11.0
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.12.0
- Dependencies - Updated Npgsql to 9.0.1

## [1.2.35] - 2024-11-15
### Changed
- Dependencies - Updated Microsoft.Extensions to 9.0.0
- Dependencies - Updated Credfeto.Enumeration to 1.1.23.685
- Dependencies - Updated Polly to 8.5.0
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.12.19
- Dependencies - Updated Meziantou.Analyzer to 2.0.179
- SDK - Updated DotNet SDK to 9.0.100
- Dependencies - Updated FunFair.Test.Common to 6.1.239.979

## [1.2.34] - 2024-11-12
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.22.677
- Dependencies - Updated Meziantou.Analyzer to 2.0.178
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.32.711
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.11.111
- Dependencies - Updated FunFair.Test.Common to 6.1.238.970

## [1.2.33] - 2024-11-08
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.21.661
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.31.691
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.10.91
- Dependencies - Updated FunFair.Test.Common to 6.1.237.951
- Dependencies - Updated xunit.analyzers to 1.17.0

## [1.2.32] - 2024-11-01
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.30.688
- Dependencies - Updated FunFair.Test.Common to 6.1.236.948
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.9.87

## [1.2.31] - 2024-11-01
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.20.657

## [1.2.30] - 2024-10-31
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.8.85

## [1.2.29] - 2024-10-31
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.19.652
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.29.685
- Dependencies - Updated FunFair.Test.Common to 6.1.235.945

## [1.2.28] - 2024-10-30
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.28.680
- Dependencies - Updated FunFair.Test.Common to 6.1.234.940
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.7.77
- Dependencies - Updated Meziantou.Analyzer to 2.0.177

## [1.2.27] - 2024-10-29
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.18.647

## [1.2.26] - 2024-10-29
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.1.233.936
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.6.72

## [1.2.25] - 2024-10-28
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.17.637
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.27.668
- Dependencies - Updated FunFair.Test.Common to 6.1.232.927
- Dependencies - Updated NSubstitute to 5.3.0

## [1.2.24] - 2024-10-27
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.5.65

## [1.2.23] - 2024-10-27
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.16.631
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.26.665
- Dependencies - Updated FunFair.Test.Common to 6.1.231.921

## [1.2.22] - 2024-10-26
### Changed
- SDK - Updated Dotnet to 9.0 RC1
- SDK - Updated DotNet SDK to 9.0.100-rc.2.24474.11
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.24.635
- Dependencies - Updated Meziantou.Analyzer to 2.0.176
- Dependencies - Updated Credfeto.Enumeration to 1.1.15.626
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.4.57
- Changed to use the incremental source generator
- Dependencies - Updated Microsoft.CodeAnalysis.Analyzers to 3.11.0
- Dependencies - Updated FunFair.Test.Common to 6.1.229.911
- Dependencies - Updated Microsoft.Extensions to 8.0.2
- Dependencies - Updated Npgsql to 8.0.5
- Dependencies - Updated Roslynator.Analyzers to 4.12.9

## [1.2.21] - 2024-09-27
### Changed
- Dependencies - Updated xunit to 2.9.2
- Dependencies - Updated Polly to 8.4.2

## [1.2.20] - 2024-09-26
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.168
- Dependencies - Updated xunit to 2.9.1
- Dependencies - Updated Roslynator.Analyzers to 4.12.6
- SDK - Updated DotNet SDK to 8.0.402

## [1.2.19] - 2024-09-16
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.12.5
- Dependencies - Updated FluentValidation to 11.10.0

## [1.2.18] - 2024-09-12
### Changed
- Dependencies - Updated Npgsql to 8.0.4

## [1.2.17] - 2024-09-06
### Changed
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.11.1
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.23.533
- Dependencies - Updated FunFair.Test.Common to 6.1.69.630

## [1.2.16] - 2024-09-01
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.22.521
- Dependencies - Updated FunFair.Test.Common to 6.1.67.620
- Dependencies - Updated Microsoft.Data.SqlClient to 5.2.2

## [1.2.15] - 2024-08-20
### Changed
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 4.11.0
- SDK - Updated DotNet SDK to 8.0.401
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.21.517
- Dependencies - Updated FunFair.Test.Common to 6.1.66.617
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.11.0

## [1.2.14] - 2024-08-15
### Changed
- SDK - Updated DotNet SDK to 8.0.400
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.11.20
- Dependencies - Updated SonarAnalyzer.CSharp to 9.32.0.97167
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.20.512
- Dependencies - Updated FunFair.Test.Common to 6.1.65.613

## [1.2.13] - 2024-08-01
### Changed
- SDK - Updated DotNet SDK to 8.0.303
- Dependencies - Updated CSharpIsNullAnalyzer to 0.1.593
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 4.10.0
- Dependencies - Updated Roslynator.Analyzers to 4.12.4
- Dependencies - Updated Meziantou.Analyzer to 2.0.163
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.19.498
- Dependencies - Updated FunFair.Test.Common to 6.1.62.556
- Dependencies - Updated Microsoft.Data.SqlClient to 5.2.1
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.10.0
- Dependencies - Updated Polly to 8.4.1

## [1.2.12] - 2024-05-16
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.12.3
- SDK - Updated DotNet SDK to 8.0.300
- Dependencies - Updated FunFair.Test.Common to 6.1.54.488
- Dependencies - Updated Credfeto.Enumeration to 1.1.7.384

## [1.2.11] - 2024-05-10
### Changed
- Dependencies - Updated xunit.analyzers to 1.13.0
- Dependencies - Updated xunit.runner.visualstudio to 2.8.0
- Dependencies - Updated xunit to 2.8.0
- Dependencies - Updated Meziantou.Analyzer to 2.0.150
- Dependencies - Updated FunFair.Test.Common to 6.1.53.472
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.10.48
- Dependencies - Updated SonarAnalyzer.CSharp to 9.25.0.90414
- Dependencies - Updated Npgsql to 8.0.3
- Dependencies - Updated Polly to 8.4.0

## [1.2.10] - 2024-04-24
### Changed
- Dependencies - Updated FluentValidation to 11.9.1
- Dependencies - Updated SonarAnalyzer.CSharp to 9.24.0.89429
- Dependencies - Updated Roslynator.Analyzers to 4.12.2

## [1.2.9] - 2024-04-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.6.354
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.11
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.14.369
- Dependencies - Updated FunFair.Test.Common to 6.1.51.455

## [1.2.8] - 2024-04-20
### Changed
- SDK - Updated DotNet SDK to 8.0.204
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.13.341
- Dependencies - Updated Meziantou.Analyzer to 2.0.149
- Dependencies - Updated Roslynator.Analyzers to 4.12.1
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.10
- Dependencies - Updated SonarAnalyzer.CSharp to 9.23.2.88755
- Dependencies - Updated xunit.analyzers to 1.12.0
- Dependencies - Updated xunit.runner.visualstudio to 2.5.8
- Dependencies - Updated xunit to 2.7.1
- Dependencies - Updated FunFair.Test.Common to 6.1.50.439

## [1.2.7] - 2024-03-30
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.12.0
- Dependencies - Updated xunit.analyzers to 1.11.0
- Dependencies - Updated SonarAnalyzer.CSharp to 9.23.0.88079
- Dependencies - Updated xunit.runner.visualstudio to 2.5.7
- Dependencies - Updated Microsoft.Extensions to 8.0.2
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.9.0
- Dependencies - Updated coverlet to 6.0.2
- Dependencies - Updated xunit to 2.7.0
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.40

## [1.2.6] - 2024-03-26
### Fixed
- Mapped nullable parameters should be handled by DBNull rather than through mapper
### Changed
- SDK - Updated DotNet SDK to 8.0.203
- Dependencies - Updated Meziantou.Analyzer to 2.0.146
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.5.315
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.12.324

## [1.2.5] - 2024-03-13
### Fixed
- Missing handlers for System.DateTime
### Changed
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.4.303
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.10.303
- Dependencies - Updated Meziantou.Analyzer to 2.0.145

## [1.2.4] - 2024-03-08
### Fixed
- Convert.ToDouble and Convert.ToDecimal typos
### Changed
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.9
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.39
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.5.0
- Dependencies - Updated FluentValidation to 11.9.0
- Dependencies - Updated SonarAnalyzer.CSharp to 9.16.0.82469
- Dependencies - Updated xunit.analyzers to 1.8.0
- Dependencies - Updated xunit to 2.6.4
- Dependencies - Updated xunit.runner.visualstudio to 2.5.6
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6169
- Dependencies - Updated FunFair.Test.Common to 6.1.27.296
- Dependencies - Updated Meziantou.Analyzer to 2.0.132

## [1.2.3] - 2023-12-05
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 9.14.0.81108
- Dependencies - Updated Roslynator.Analyzers to 4.7.0
- Dependencies - Updated Meziantou.Analyzer to 2.0.119
- Dependencies - Updated Npgsql to 8.0.1

## [1.2.2] - 2023-11-25
### Changed
- Used ThisAssembly.AssemblyInfo to generate static version information
- Dependencies - Updated SonarAnalyzer.CSharp to 9.12.0.78982
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.38
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.3.1
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.8.0
- SDK - Updated DotNet SDK to 8.0.100
- Dependencies - Updated Microsoft.Extensions to 8.0.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.4.198
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.8.14
- Dependencies - Updated Polly to 8.2.0
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.1.168
- Dependencies - Updated xunit.analyzers to 1.6.0
- Dependencies - Updated xunit to 2.6.2
- Dependencies - Updated xunit.runner.visualstudio to 2.5.4
- Dependencies - Updated Npgsql to 8.0.0
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 4.8.0
- Dependencies - Updated FluentValidation to 11.8.1
- Dependencies - Updated Roslynator.Analyzers to 4.6.4
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.4.0
- Dependencies - Updated FunFair.Test.Common to 6.1.21.247
- Dependencies - Updated Meziantou.Analyzer to 2.0.112

## [1.2.1] - 2023-09-14
### Changed
- Dependencies - .NET 8 Preview 3
- Dependencies - Updated coverlet to 6.0.0
- Dependencies - Updated FunFair.Test.Common to 6.1.1.49
- Dependencies - Updated Microsoft.Extensions to 7.0.1
- Dependencies - Updated Polly to 7.2.4
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 4.7.0
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.7.30
- Dependencies - Updated xunit.analyzers to 1.2.0
- Dependencies - Updated FluentValidation to 11.7.1
- Dependencies - Updated xunit to 2.5.0
- Dependencies - Updated xunit.runner.visualstudio to 2.5.0
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.37
- Dependencies - Updated Roslynator.Analyzers to 4.5.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.2.121
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.7.2
- Dependencies - Updated SonarAnalyzer.CSharp to 9.9.0.77355
- Dependencies - Updated Meziantou.Analyzer to 2.0.84
- Dependencies - Updated NSubstitute to 5.1.0
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.0.138
- SDK - Updated DotNet SDK to 8.0.100-rc.1.23455.8

## [1.2.0] - 2023-04-28
### Changed
- Changed so that OpenConnection is part of the retried part
- Dependencies - Updated FluentValidation to 11.5.2
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.0.9.588
- Dependencies - Updated FunFair.Test.Common to 6.0.30.633
- Dependencies - Updated Roslynator.Analyzers to 4.3.0
- Dependencies - Updated Npgsql to 7.0.4
- Dependencies - Updated SonarAnalyzer.CSharp to 9.0.0.68202
- Dependencies - Updated Meziantou.Analyzer to 2.0.43
- Switched to use ValueTask

## [1.1.2] - 2023-03-31
### Added
- Provider for SqlServer
### Fixed
- Case where DBNull wasn't explicitly checked
### Changed
- FF-1429 - Updated Meziantou.Analyzer to 2.0.19
- FF-1429 - Updated FunFair.Test.Common to 6.0.26.2754
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.54.0.64047
- FF-1429 - Updated FluentValidation to 11.5.1
- FF-1429 - Updated Microsoft.Extensions to 7.0.1
- Dependencies - Updated SonarAnalyzer.CSharp to 8.55.0.65544
- Dependencies - Updated Meziantou.Analyzer to 2.0.28

## [1.1.1] - 2023-02-26
### Changed
- FF-1429 - Updated Credfeto.Enumeration.Source.Generation to 1.0.7.19
- FF-1429 - Updated FunFair.Test.Common to 6.0.25.2731

## [1.1.0] - 2023-02-24
### Changed
- First fully working version
- Used CALL for stored procedures
- FF-1429 - Updated Meziantou.Analyzer to 2.0.18
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.53.0.62665
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.5.0
- FF-1429 - Updated Npgsql to 7.0.2
- FF-1429 - Updated Credfeto.Enumeration.Source.Generation to 1.0.6.18
- FF-1429 - Updated FunFair.Test.Common to 6.0.24.2725
- FF-1429 - Updated Microsoft.CodeAnalysis.CSharp.Workspaces to 4.5.0

## [0.0.1] - 2023-02-23
### Added
- Simple generation for stored procedures and user defined functions
### Changed
- FF-1429 - Updated FunFair.Test.Common to 6.0.20.2640
- FF-1429 - Updated NSubstitute to 5.0.0
- FF-3881 - Updated DotNet SDK to 7.0.200

## [0.0.0] - Project created