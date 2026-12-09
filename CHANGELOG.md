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
- New error-level build check (DotNetToolsMustBeNativeAotPolicy) requires dotnet tool projects (PackAsTool) to be published as native AOT and trimmed, so the tool stays fast to start and self-contained; projects can opt out with BuildCheckAllowNonAotTool, which must be given a reason
### Fixed
- Restored the coverage exclusion for ConsoleAppFramework generated sources
### Changed
- Publish buildcheck as a native AOT, trimmed, per-RID dotnet tool - #490
- Parse the command line with ConsoleAppFramework, keeping -Solution, -WarningAsErrors and -PreReleaseBuild as aliases - #490
- SDK - Updated DotNet SDK to 11.0.101
### Deprecated
### Removed
### Deployment Changes

<!--
Releases that have at least been deployed to staging, BUT NOT necessarily released to live.  Changes should be moved from [Unreleased] into here as they are merged into the appropriate release branch
-->

## [474.2.22] - 2026-11-17
### Added
- Build check - MustNotDisableUnexpectedWarnings now also checks Directory.Build.props/targets and imported files, and flags WarningsNotAsErrors; new checks MustNotDisableAnalyzers, MustNotSuppressInSource (assembly/module SuppressMessage, GlobalSuppressions.cs) and MustNotDowngradeGlobalConfig (.globalconfig severity downgrades); TreatWarningsAsErrors and analysis properties are now also verified in imported files (#486)
- Check refusing explicit Microsoft.DotNet.ILCompiler package references (#492)
- Build check - added a --self-test switch that starts the app, builds the service provider and resolves all checks without doing any work, so a broken install can be spotted quickly (exit 0 on success, exit 1 with a one-line reason on stderr on failure), and a --help/-h switch to show usage (#496)
### Fixed
- MustHaveIncludeAssetsOnPackageReference now expects IncludeAssets "compile;runtime;native" for SkiaSharp.NativeAssets.* and HarfBuzzSharp.NativeAssets.* packages (prefix match) (#502)
### Changed
- Tests - CanCheckOverrideTests now run the production check registrations instead of hand-copied checks (#480)
- Tests - Private async test helpers return ValueTask instead of Task (#479)
- IncludeAssets policy overrides and tests for Microsoft.Extensions.Http.Resilience and Microsoft.Extensions.Telemetry.Abstractions (duplicate LoggerMessage generator, #462)
- Dependencies - Updated Nullable.Extended.Analyzer to 1.19.0
- Dependencies - Updated FunFair.Test to 6.4.7.2960
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.7.2960
- Dependencies - Updated xunit.analyzers to 2.3.0
- Dependencies - Updated xunit.v3 to 4.0.3
- SDK - Updated DotNet SDK to 11.0.100
- Dependencies - Updated SonarAnalyzer.CSharp to 10.36.0.15337
- Dependencies - Updated Microsoft.Extensions to 11.0.0
- Dependencies - Updated Microsoft.NET.Test.Sdk to 18.12.0
- Dependencies - Updated NuGet to 8.0.0
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 2.2.0
- Dependencies - Updated Meziantou.Analyzer to 3.0.341
- Dependencies - Updated Credfeto.Enumeration to 1.2.160.2579
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.29.2704
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.144.1853

## [474.2.21] - 2026-10-23
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.17.1
- EnableConfigurationBindingGenerator=true is now required on packable or publishable projects, and EnableMicrosoftExtensionsConfigurationBinderSourceGenerator (which no package reads) is now rejected in every project
### Deployment Changes
- Before upgrading, replace <EnableMicrosoftExtensionsConfigurationBinderSourceGenerator>true</EnableMicrosoftExtensionsConfigurationBinderSourceGenerator> with <EnableConfigurationBindingGenerator>true</EnableConfigurationBindingGenerator> in every project; set IsPublishable=false on projects that are not packable or executables to skip the check

## [474.2.20] - 2026-10-22
### Changed
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.12.1
- Dependencies - Updated Microsoft.NET.Test.Sdk to 18.11.0
- Dependencies - Updated Microsoft.Extensions to 10.0.13
- SDK - Updated DotNet SDK to 10.0.402
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.20.2501
- Dependencies - Updated Nullable.Extended.Analyzer to 1.17.0
- Dependencies - Updated Meziantou.Analyzer to 3.0.316
- MustHaveIncludeAssetsOnPackageReference now requires IncludeAssets compile;runtime;analyzers;build;buildTransitive for Microsoft.Extensions.Configuration.Binder so its configuration binding source generator runs; projects referencing it with compile;runtime must update to the new value

## [474.2.19] - 2026-10-12
### Added
- IncludeAssets override for BenchmarkDotNet (compile;runtime;buildTransitive), required by the BenchmarkDotNet 0.16 build step
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 10.35.0.4138
- Dependencies - Updated Roslynator.Analyzers to 5.0.1
- Dependencies - Updated xunit.analyzers to 2.2.0
- Dependencies - Updated xunit.v3 to 4.0.2
- Dependencies - Updated Meziantou.Analyzer to 3.0.299

## [474.2.18] - 2026-09-26
### Changed
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.13
- Dependencies - Updated Meziantou.Analyzer to 3.0.290
- Project Features check now validates each feature individually so they can appear in any order, rejects unknown and duplicated features, and allows runtime-async=on|off only for net11.0 or later targets

## [474.2.17] - 2026-09-20
### Added
- IncludeAssets override for Microsoft.Extensions.Http.Resilience (compile;runtime;buildTransitive)
### Changed
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.12
- Dependencies - Updated Meziantou.Analyzer to 3.0.264

## [474.2.16] - 2026-09-17
### Fixed
- MustHaveIncludeAssetsOnPackageReference now expects build;buildTransitive in IncludeAssets for Serilog, since it ships a targets file required for NativeAOT trim-safety
### Changed
- Dependencies - Updated xunit.analyzers to 2.1.0
- Dependencies - Updated xunit.v3 to 4.0.1
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.138.1557
- Dependencies - Updated Meziantou.Analyzer to 3.0.259
- Dependencies - Updated Microsoft.NET.Test.Sdk to 18.10.1

## [474.2.15] - 2026-09-11
### Fixed
- MustHaveIncludeAssetsOnPackageReference now allows ErikEJ.DacFX.SqlServer.Rules and ErikEJ.DacFX.TSQLSmellSCA to keep build;buildTransitive in IncludeAssets, since their DacPac SQL analyzers need it to activate at build time
- MustHaveAnalyzerPackage, MustHaveIncludeAssetsOnPackageReference and MustHaveSourceLinkPackage now recognise multi-token or all-encompassing PrivateAssets/ExcludeAssets values (e.g. ExcludeAssets="all" or "runtime;build") as analyzer-style, instead of only an exact match
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.16.6891
- SDK - Updated DotNet SDK to 10.0.401
- Dependencies - Updated Credfeto.Enumeration to 1.2.154.2267
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.137.1543
- Dependencies - Updated SonarAnalyzer.CSharp to 10.34.0.3385
- Dependencies - Updated Microsoft.Extensions to 10.0.12
- Dependencies - Updated Microsoft.NET.Test.Sdk to 18.10.0
- Dependencies - Updated Meziantou.Analyzer to 3.0.235
- Dependencies - Updated FunFair.Test to 6.4.6.2749
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.6.2749

## [474.2.14] - 2026-08-25
### Fixed
- Require build/buildTransitive IncludeAssets for Microsoft.NET.Test.Sdk

## [474.2.13] - 2026-08-25
### Fixed
- MustHaveIncludeAssetsOnPackageReference now requires the analyzers asset for System.Reactive package references, since it ships analyzers
- MustHaveIncludeAssetsOnPackageReference now requires build and buildTransitive assets for Microsoft.CodeAnalysis.CSharp and Microsoft.CodeAnalysis.CSharp.Workspaces package references, since narrowing them to the default drops the RS10xx analyzer-usage-correctness rules

## [474.2.12] - 2026-08-24
### Added
- Add 6 project checks flagging legacy xunit test-host package variants (xunit, xunit.v3, xunit.v3.mtp-v2, xunit.v3.mtp-off, xunit.v3.aot, xunit.v3.aot.mtp-off) in favour of the canonical xunit.v3.aot.mtp-v2 package; xunit (v2) is checked on Library-output test projects, the xunit.v3 variants on Exe-output test projects (UseMicrosoftTestingPlatformRunner)
- Added a project check enforcing an IncludeAssets policy on PackageReference elements, exempting analyzer-style references
### Fixed
- Fix pre-existing IDE1006/IDE0022 naming and style violations surfaced by the FunFair.CodeAnalysis 7.2.13.2323 bump (SCREAMING_CASE const field naming, block-bodied test methods)
- Fix PH2071 (duplicate code shape) false positive between Setup.cs's ProjectReferences and StaticCodeAnalysis methods, surfaced by the newer Philips.CodeAnalysis.DuplicateCodeAnalyzer version, matching the existing suppression pattern already used for the other two similarly-shaped registration methods
- Add explicit IncludeAssets to this repo's own PackageReference elements, bringing it into compliance with the new MustHaveIncludeAssetsOnPackageReference check and the existing convention already used in other FunFair repos (e.g. funfair-build-version)
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.152.2216
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.136.1515
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.13.2323
- Dependencies - Updated CSharpIsNullAnalyzer to 0.2.19
- Dependencies - Updated Meziantou.Analyzer to 3.0.177
- Dependencies - Updated Roslynator.Analyzers to 5.0.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.33.0.1635
- ShouldUseAlternatePackage now takes an explicit ProjectType (Library and/or Exe) flags parameter instead of unconditionally exempting Exe-output projects, so a check can opt into covering test projects (which are OutputType=Exe under UseMicrosoftTestingPlatformRunner); all existing checks pass ProjectType.Library to preserve their current behaviour
- Extract the Exe-coverage guard in ShouldUseAlternatePackage into a named local (checkCoversExeShapedProjects) for readability

## [474.2.11] - 2026-08-20
### Added
- Add DotNetToolsMustNotDisableRidSpecificPackagesPolicy project check: flags dotnet-tool projects that set CreateRidSpecificToolPackages to false while still declaring RuntimeIdentifiers/ToolPackageRuntimeIdentifiers, which silently stops RID-specific tool packages being produced
### Fixed
- Restored RID-specific tool packages (e.g. FunFair.BuildCheck.linux-x64) for FunFair.BuildCheck, which had silently stopped publishing since CreateRidSpecificToolPackages was set to false
### Changed
- Dependencies - Updated FunFair.Test.Common and FunFair.Test.Source.Generator to 6.4.0.2617, using the new AOT-compatible xunit.v3.aot.mtp-v2 test host package

## [474.2.10] - 2026-08-19
### Fixed
- SDK - Restored framework-dependent tool packaging for FunFair.BuildCheck under .NET SDK 10.0.400, whose new RID-specific tool packaging behaviour collided on DotnetToolSettings.xml across the project's RuntimeIdentifiers (NU5118)
### Changed
- Test code now consistently uses TestBase.GetSubstitute() instead of a mix of GetSubstitute() and Substitute.For() for creating NSubstitute mocks
- Dependencies - Updated AsyncFixer to 2.1.0
- Dependencies - Updated Credfeto.Enumeration to 1.2.151.2192
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.135.1491
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.7.23
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 2.0.0
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 2.0.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.32.0.713
- Dependencies - Updated NSubstitute to 6.2.0
- SDK - Updated DotNet SDK to 10.0.400
- Dropped net9.0: all projects now target net10.0 only (#434)
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.12.2288
- Dependencies - Updated FunFair.Test to 6.3.8.2585
- Dependencies - Updated FunFair.Test.Source.Generator to 6.3.8.2585
- Dependencies - Updated Microsoft.Extensions to 10.0.11
- Dependencies - Updated NuGet to 7.9.0
- Dependencies - Updated xunit.analyzers to 2.0.0
- Dependencies - Updated xunit.v3 to 4.0.0
- Dependencies - Updated Microsoft.NET.Test.Sdk to 18.9.0
- Dependencies - Updated Roslynator.Analyzers to 4.16.1
- Dependencies - Updated Meziantou.Analyzer to 3.0.165

## [474.2.9] - 2026-07-01
### Added
- Ban `<AssemblyAttribute>` items in csproj files (e.g. used to smuggle in `InternalsVisibleToAttribute` or other assembly-level attributes, bypassing the existing InternalsVisibleTo item check)
### Fixed
- GlobalJsonIsLatest now validates the SDK version independently of the rollForward policy (previously a global.json without rollForward skipped the version check)
- Named checkConfiguration argument explicitly in CheckRunner.CheckAsync call
- Projects with `<IsTestProject>false</IsTestProject>` no longer require the `UnitTests.props` import or `UseMicrosoftTestingPlatformRunner`/`OutputType=Exe` test-runner properties
### Changed
- SolutionChecks now load and parse global.json once per solution via a shared loader and de-duplicate the GlobalJson checks through a common base class
- Optimise FunFair.BuildCheck.ProjectChecks: parse each project once and make trivial property checks data-driven
- ProjectChecks now cache derived project XML node collections per .csproj to avoid repeated XPath scans during validation
- ProjectChecks now register trivial property rules through shared data-driven setup and consolidate the mirrored tests into theory-based coverage
- SDK - Updated DotNet SDK to 10.0.301

## [474.2.8] - 2026-06-08
### Added
- Check that SuppressTrimAnalysisWarnings is set to false when present
- Ban WarningsNotAsErrors from being defined in project files

## [474.2.7] - 2026-06-04
### Added
- Increased code coverage to 100% for FunFair.BuildCheck.ProjectChecks
### Fixed
- Allow IsTestingPlatformApplication=false and TestingPlatformDotnetTestSupport on non-test Library projects that reference xunit packages
- GeneratedCodeAttribute exclusion regex in UnitTests.props now correctly excludes source-generated types from coverage reports
### Changed
- Removed unreachable dead-code null guards from FunFair.BuildCheck.ProjectChecks
- Converted DoesNotReferenceByDllTests to use [Theory]/[InlineData] instead of duplicate [Fact] methods
### Removed
- Removed pre-.NET 9 conditional compilation guards and dead fallback code from FunFair.BuildCheck.Runner

## [474.2.6] - 2026-06-03
### Added
- Unit tests for FunFair.BuildCheck.Helpers to achieve 100% code coverage
- Unit tests for FunFair.BuildCheck.SolutionChecks to achieve 100% code coverage
- Unit tests for FunFair.BuildCheck.Runner to achieve 100% code coverage
- Added tests for FunFair.BuildCheck.ProjectChecks project checks
- MustNotUseInternalsVisibleTo rule: fail the build whenever InternalsVisibleTo is present in any .csproj file
- Additional unit tests to raise FunFair.BuildCheck.Runner code coverage to 95.7%
- XUnitV3ProjectsShouldDefineIsTestingPlatformApplication: errors when an xunit.v3 test project does not define IsTestingPlatformApplication=true, or when a project with IsTestProject=false defines it
- TestHarness Exe projects must define TestingPlatformDotnetTestSupport=false and IsTestProject=false
- TestHarness Exe projects must define IsTestingPlatformApplication=false
### Changed
- Exclude source-generated code (GeneratedCode attribute) from coverage measurements
- XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport: now also errors when a project with IsTestProject=false defines TestingPlatformDotnetTestSupport

## [474.2.5] - 2026-05-22
### Added
- Unit tests for FunFair.BuildCheck.Helpers to achieve 100% code coverage
- Unit tests for FunFair.BuildCheck.Interfaces to achieve 100% code coverage

## [474.2.4] - 2026-05-22
### Added
- Test projects must import the UnitTests.props file
- `MustNotSpecifyBothPublishAotAndPublishReadyToRunPolicy`: error if both `PublishAot` and `PublishReadyToRun` are set to `true`
### Fixed
- Disabled local publish step for multi-target-framework tool project to fix pre-commit hook
### Changed
- SDK - Updated DotNet SDK to 10.0.200
- `ProjectsShouldHaveTrimAnalyzerConfiguredPolicy`: `EnableTrimAnalyzer` must be `true` or `false`; must be `true` when `IsTrimmable` is `true`
### Removed
- Removed `PublishableProjectsThatPassTrimAnalyzerShouldHavePublishedTrimmedSetPolicy` - was permanently disabled and served no purpose

## [474.2.3] - 2026-02-10
### Removed
- Requirement that dotnet tools and code analysis have symbols

## [474.2.2] - 2026-02-06
### Changed
- Prohibit CodeAnalysisRuleset property
- SDK - Updated DotNet SDK to 10.0.102
- Dotnet tools should use ``symbols.nupkg`` rather than ``snupkg`` to avoid NU5017

## [474.2.1] - 2025-09-23
### Fixed
- Projects in folders

## [474.2.0] - 2025-09-22
### Added
- Support for Slnx files
### Changed
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.2
- SDK - Updated DotNet SDK to 9.0.305
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.24.1452
- Dependencies - Updated Meziantou.Analyzer to 2.0.218
- Dotnet 10

## [474.1.6] - 2025-09-02
### Changed
- Dependencies - Updated xunit.v3 to 3.0.1
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.1
- Dependencies - Updated Meziantou.Analyzer to 2.0.213
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.9.1
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.23.1420
- Excluded auto-generated projects

## [474.1.5] - 2025-08-16
### Added
- Check for duplicate properties

## [474.1.4] - 2025-08-15
### Added
- Check for <WarnOnPackingNonPackableProject> property on non-packable projects so can build with warnings as errors without getting errors saying that the explicitly <IsPackable>false</IsPackable> project couldn't be packed
### Changed
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.8.0

## [474.1.3] - 2025-08-14
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6581
- Dependencies - Updated NuGet to 6.14.0
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.14.15
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.14.1
- Dependencies - Updated xunit.analyzers to 1.23.0
- Dependencies - Updated xunit.v3 to 3.0.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.15.0.120848
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.0
- Dependencies - Updated Roslynator.Analyzers to 4.14.0
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 1.6.4
- Dependencies - Updated Microsoft.Extensions to 9.0.8
- Dependencies - Updated Meziantou.Analyzer to 2.0.212
- SDK - Updated DotNet SDK to 9.0.304
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.7.0
- Dependencies - Updated Credfeto.Enumeration to 1.2.127.1366
- Dependencies - Updated FunFair.Test.Common to 6.1.285.1620
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.22.1366
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.114.790
- Switched Must user open api analyzers to must not as building with net10 reports warnings The IncludeOpenAPIAnalyzers property and its associated MVC API analyzers are deprecated and will be removed in a future release.

## [474.1.2] - 2025-04-26
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.79.1071
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.66.501
- Dependencies - Updated Meziantou.Analyzer to 2.0.199
### Removed
- CSharpier.MSBuild as it does too much e.g. formats projects when don't want it to

## [474.1.1] - 2025-04-24
### Fixed
- Case sensitivity issues
### Changed
- Dependencies - Updated xunit.analyzers to 1.21.0
- Dependencies - Updated xunit.v3 to 2.0.1
- Dependencies - Updated SonarAnalyzer.CSharp to 10.8.0.113526
- Dependencies - Updated Microsoft.Extensions to 9.0.4
- SDK - Updated DotNet SDK to 9.0.203
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.79.1041
- Dependencies - Updated FunFair.Test.Common to 6.1.268.1269
- Dependencies - Updated Meziantou.Analyzer to 2.0.197
- Dependencies - Updated Credfeto.Enumeration to 1.2.77.1054
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.64.491
- Dependencies - Updated CSharpier.MSBuild to 1.0.0

## [474.1.0] - 2025-03-24
### Added
- Check for CSharpier.MSBuild
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6495
- Dependencies - Updated xunit to 2.9.3
- Dependencies - Updated Microsoft.Sbom.Targets to 3.1.0
- Dependencies - Updated xunit.analyzers to 1.20.0
- Dependencies - Updated xunit.runner.visualstudio to 3.0.2
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.13.0
- Dependencies - Updated Roslynator.Analyzers to 4.13.1
- Dependencies - Updated SonarAnalyzer.CSharp to 10.7.0.110445
- Dependencies - Updated NuGet to 6.13.2
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.56.380
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.13.61
- Dependencies - Updated Microsoft.Extensions to 9.0.3
- Dependencies - Updated Credfeto.Enumeration to 1.2.70.976
- SDK - Updated DotNet SDK to 9.0.202
- Dependencies - Updated Meziantou.Analyzer to 2.0.189
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.73.978
- Dependencies - Updated FunFair.Test.Common to 6.1.265.1215
- Xunit v3 tests

## [474.0.22] - 2024-12-17
### Added
- Check for projects having the Microsoft SBOM tool
- Check for GenerateSBOM setting on packable projects
### Changed
- Dependencies - Updated ThisAssembly.AssemblyInfo to 1.5.0
- SDK - Update DotNet to 9.0 RC1
- Dependencies - Updated xunit to 2.9.2
- Dependencies - Updated Roslynator.Analyzers to 4.12.9
- Dependencies - Updated NSubstitute to 5.3.0
- Dependencies - Updated xunit.analyzers to 1.17.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.32.711
- Dependencies - Updated Microsoft.Extensions to 9.0.0
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.12.19
- Dependencies - Updated NuGet to 6.12.1
- Dependencies - Updated FunFair.Test.Common to 6.1.239.979
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.12.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.3.0.106239
- Dependencies - Updated Meziantou.Analyzer to 2.0.182
- Dependencies - Updated Credfeto.Enumeration to 1.2.40.746
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.28.176
- SDK - Updated DotNet SDK to 9.0.101

## [474.0.21] - 2024-07-12
### Added
- Check of NuGetAuditLevel
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.7.384
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.10.48
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.10.0
- Dependencies - Updated Roslynator.Analyzers to 4.12.4
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.18.436
- Dependencies - Updated NuGet to 6.10.1
- Dependencies - Updated CSharpIsNullAnalyzer to 0.1.593
- Dependencies - Updated xunit.analyzers to 1.15.0
- Dependencies - Updated xunit.runner.visualstudio to 2.8.2
- Dependencies - Updated xunit to 2.9.0
- SDK - Updated DotNet SDK to 8.0.303
- Dependencies - Updated Meziantou.Analyzer to 2.0.160
- Dependencies - Updated Microsoft.Extensions to 8.0.2
- Dependencies - Updated FunFair.Test.Common to 6.1.62.556
- Dependencies - Updated SonarAnalyzer.CSharp to 9.29.0.95321

## [474.0.20] - 2024-04-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.6.354
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.11
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.14.369
- Dependencies - Updated FunFair.Test.Common to 6.1.51.455
- Dependencies - Updated SonarAnalyzer.CSharp to 9.24.0.89429
### Removed
- Removed test link to coverlet
- Removed test link to teamcity test adapter

## [474.0.19] - 2024-04-18
### Changed
- Dependencies - Updated coverlet to 6.0.2
- Dependencies - Updated Microsoft.Extensions to 8.0.1
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.5.315
- SDK - Updated DotNet SDK to 8.0.204
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.13.341
- Dependencies - Updated SonarAnalyzer.CSharp to 9.23.2.88755
- Dependencies - Updated xunit.analyzers to 1.12.0
- Dependencies - Updated xunit.runner.visualstudio to 2.5.8
- Dependencies - Updated xunit to 2.7.1
- Dependencies - Updated FunFair.Test.Common to 6.1.50.439
- Dependencies - Updated Roslynator.Analyzers to 4.12.1
- Dependencies - Updated Meziantou.Analyzer to 2.0.149

## [474.0.18] - 2024-02-26
### Added
- Publishable check for EnableRequestDelegateGenerator
- Publishable check for PublishTrimmed when EnableTrimAnalyzer=true
- Check for EnableTrimAnalyzer=true|false
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6169
- Dependencies - Updated Microsoft.Extensions to 8.0.1
- Dependencies - Updated ThisAssembly.AssemblyInfo to 1.4.3
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.9.0
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.9.28
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.2.267
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.8.274
- Dependencies - Updated FunFair.Test.Common to 6.1.41.357
- Dependencies - Updated NSubstitute.Analyzers.CSharp to 1.0.17
- Dependencies - Updated NuGet to 6.9.1
- Dependencies - Updated xunit.analyzers to 1.11.0
- Dependencies - Updated xunit.runner.visualstudio to 2.5.7
- Dependencies - Updated xunit to 2.7.0
- SDK - Updated DotNet SDK to 8.0.201
- Dependencies - Updated Roslynator.Analyzers to 4.11.0
- Dependencies - Updated SonarAnalyzer.CSharp to 9.20.0.85982
- Dependencies - Updated coverlet to 6.0.1
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.40
- Dependencies - Updated Meziantou.Analyzer to 2.0.145

## [474.0.17] - 2023-12-24
### Changed
- Passed in ICheckConfiguration into the check runner

## [474.0.16] - 2023-12-24
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.7.0
- Dependencies - Updated Nullable.Extended.Analyzer to 1.14.6129
- Dependencies - Updated FunFair.Test.Common to 6.1.23.276
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.9
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.39
- Used common base class for simple PropertyGroup value checks
- Made project loading async
- Dependencies - Updated Meziantou.Analyzer to 2.0.127
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.5.0
- Dependencies - Updated SonarAnalyzer.CSharp to 9.16.0.82469
- Dependencies - Updated xunit.analyzers to 1.8.0
- Dependencies - Updated xunit to 2.6.4
- Dependencies - Updated xunit.runner.visualstudio to 2.5.6

## [474.0.15] - 2023-11-18
### Changed
- Dependencies - Updated NuGet to 6.8.0

## [474.0.14] - 2023-11-17
### Changed
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.1.168
- Dependencies - Updated FunFair.Test.Common to 6.1.19.238

## [474.0.13] - 2023-11-15
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.6.2
- Dependencies - Updated xunit.analyzers to 1.5.0
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.4.0
- SDK - Updated DotNet SDK to 8.0.100
- Dependencies - Updated Microsoft.Extensions to 8.0.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.4.198
- Dependencies - Updated Meziantou.Analyzer to 2.0.110
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.8.14
- Dependencies - Updated FunFair.Test.Common to 6.1.18.233

## [474.0.12] - 2023-11-10
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 9.12.0.78982
- Dependencies - Updated xunit.analyzers to 1.4.0
- Dependencies - Updated xunit.runner.visualstudio to 2.5.3
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.38
- Dependencies - Updated Roslynator.Analyzers to 4.6.1
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.3.1
- Dependencies - Updated xunit to 2.6.1
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.8.0
- Dependencies - Updated Meziantou.Analyzer to 2.0.106
- Dependencies - Updated FunFair.Test.Common to 6.1.16.218

## [474.0.11] - 2023-10-12
### Changed
- Dependencies - Updated xunit.analyzers to 1.3.0
- Dependencies - Updated xunit to 2.5.1
- Dependencies - Updated xunit.runner.visualstudio to 2.5.1
- Dependencies - Updated SonarAnalyzer.CSharp to 9.11.0.78383
- Dependencies - Updated Meziantou.Analyzer to 2.0.93
- SDK - Updated DotNet SDK to 8.0.100-rc.2.23502.2
- Dependencies - Updated FunFair.Test.Common to 6.1.12.182

## [474.0.10] - 2023-09-16
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.1.10.156
- SDK - Updated DotNet SDK to 8.0.100-rc.1.23455.8
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.3.138
- Dependencies - Updated SonarAnalyzer.CSharp to 9.10.0.77988

## [474.0.9] - 2023-09-14
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 9.9.0.77355
- Dependencies - Updated NSubstitute to 5.1.0
- SDK - Updated DotNet SDK to 7.0.401
- Dependencies - Updated Meziantou.Analyzer to 2.0.85
- Dependencies - Updated FunFair.Test.Common to 6.1.9.149
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.0.138

## [474.0.8] - 2023-08-30
### Changed
- Dependencies - Updated FunFair.Test.Common to 6.1.7.129
- Dependencies - Updated SonarAnalyzer.CSharp to 9.8.0.76515
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.37
- Dependencies - Updated Roslynator.Analyzers to 4.5.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.2.121
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.7.2
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.0.16.111

## [474.0.7] - 2023-08-18
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.82
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.7.1
- Dependencies - Updated FunFair.Test.Common to 6.1.6.127

## [474.0.6] - 2023-08-10
### Changed
- SDK - Updated DotNet SDK to 7.0.400
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.1.87
- Dependencies - Updated Meziantou.Analyzer to 2.0.81
- Dependencies - Updated Roslynator.Analyzers to 4.4.0
- Dependencies - Updated SonarAnalyzer.CSharp to 9.7.0.75501
- Dependencies - Updated xunit.analyzers to 1.2.0
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.7.0
- Dependencies - Updated NonBlocking to 2.1.2
- Dependencies - Updated xunit to 2.5.0
- Dependencies - Updated xunit.runner.visualstudio to 2.5.0
- Dependencies - Updated FunFair.Test.Common to 6.1.5.120
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.7.30
- Dependencies - Updated NuGet to 6.7.0

## [474.0.5] - 2023-08-02
### Changed
- Dependencies - Updated Microsoft.Extensions to 7.0.1
- Dependencies - Updated NuGet to 6.6.1

## [474.0.4] - 2023-08-01
### Added
- Packages on new NuGet feed
### Removed
- Packages on MyGet feed as MyGet has disappeared completely

## [474.0.3] - 2023-06-20
### Removed
- Dotnet 8 preview

## [474.0.2] - 2023-06-02
### Changed
- SDK - Updated DotNet SDK to 7.0.203
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.0.9.588
- Dependencies - Updated Roslynator.Analyzers to 4.3.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.0.18
- Dependencies - .NET 8 Preview 3
- Added EnableMicrosoftExtensionsConfigurationBinderSourceGenerator Policy
- Added JsonSerializerIsReflectionEnabledByDefault Policy
- Added OptimizationPreference Policy
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.6.40
- Dependencies - Updated NuGet to 6.6.0
- Dependencies - Updated coverlet to 6.0.0
- Dependencies - Updated Meziantou.Analyzer to 2.0.56
- Dependencies - Updated SonarAnalyzer.CSharp to 9.2.0.71021
- Dependencies - Updated FunFair.Test.Common to 6.1.1.49
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.6.1

## [474.0.1] - 2023-04-02
### Added
- Checks for nuget package symbol generation on packages
- Checks for nuget package symbol format on packages
- Checks for code analyzer extended checking on analyzer packages
### Changed
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.0.7.19
- Dependencies - Updated FunFair.Test.Common to 6.0.26.2754
- Dependencies - Updated Microsoft.Extensions to 7.0.4
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.5.0
- Dependencies - Updated NuGet to 6.5.0
- Dependencies - Updated SonarAnalyzer.CSharp to 8.55.0.65544
- Dependencies - Updated Meziantou.Analyzer to 2.0.29

## [474.0.0] - 2023-03-17
### Changed
- FF-1429 - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.8
- FF-1429 - Updated Meziantou.Analyzer to 2.0.14
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.52.0.60960
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.5.22
- FF-1429 - Updated NSubstitute to 5.0.0
- FF-1429 - Updated FunFair.Test.Common to 6.0.21.2653
- FF-1429 - Updated Microsoft.Extensions to 7.0.3
- FF-3881 - Updated DotNet SDK to 7.0.200
- SDK - Updated DotNet SDK to 7.0.202
- Forced version to be greater than what got accidentally uploaded, marked as do not use, but dotnet insists on installing

## [6.3.5] - 2023-01-22
### Added
- Special cases for non-abstraction packages that are ok to be used in test projects
### Changed
- FF-1429 - Updated FunFair.Test.Common to 6.0.17.2561
- FF-1429 - Updated Meziantou.Analyzer to 2.0.10
- FF-1429 - Updated NSubstitute.Analyzers.CSharp to 1.0.16

## [6.3.4] - 2023-01-19
### Changed
- FF-1429 - Updated Roslynator.Analyzers to 4.2.0
- FF-1429 - Updated xunit.analyzers to 1.1.0
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.4.1
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.51.0.59060
- FF-1429 - Updated NonBlocking to 2.1.1
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.4.33
- FF-1429 - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.2.32
- FF-1429 - Updated Microsoft.Extensions to 7.0.2
- FF-3881 - Updated DotNet SDK to 7.0.102
- FF-1429 - Updated Meziantou.Analyzer to 2.0.8
- FF-1429 - Updated Credfeto.Enumeration.Source.Generation to 1.0.5.17
- FF-1429 - Updated FunFair.Test.Common to 6.0.16.2535

## [6.3.3] - 2022-11-09
### Changed
- FF-1429 - Updated NuGet to 6.4.0

## [6.3.2] - 2022-11-09
### Changed
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.4.27
- FF-1429 - Updated Meziantou.Analyzer to 1.0.746
- FF-1429 - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.2.30
- Added special exclusion for test projects

## [6.3.1] - 2022-11-08
### Changed
- FF-1429 - Updated Microsoft.Extensions to 7.0.0
- FF-1429 - Updated Credfeto.Enumeration.Source.Generation to 0.0.7.9
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.48.0.56517

## [6.3.0] - 2022-11-08
### Added
- Additional analyzers
- Requirements that analyzers be referenced with ExcludeAssets='runtime'
### Changed
- FF-1429 - Updated Microsoft.Extensions to 6.0.1
- FF-1429 - Updated NuGet to 6.3.1
- FF-1429 - Updated xunit to 2.4.2
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.47.0.55603
- FF-1429 - Updated coverlet to 3.2.0
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.4.0
- FF-1429 - Updated FunFair.Test.Common to 6.0.7.2278
- FF-1429 - Updated AsyncFixer to 1.6.0
- FF-1429 - Updated FunFair.CodeAnalysis to 5.9.0.1493
- FF-1429 - Updated Meziantou.Analyzer to 1.0.745
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.3.48
- FF-1429 - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 1.1.7
- FF-1429 - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.2.29
- FF-1429 - Updated Roslynator.Analyzers to 4.1.2
- FF-1429 - Updated SecurityCodeScan.VS2019 to 5.6.7
- FF-1429 - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.7

## [6.2.0] - 2022-09-20
### Added
- Dotnet 7 specific checks
### Changed
- FF-1429 - Updated Microsoft.Extensions to 6.0.2
- FF-1429 - Updated Meziantou.Analyzer to 1.0.730

## [6.1.0] - 2022-09-11
### Changed
- FF-1429 - Updated FunFair.Test.Common to 6.0.0.1932
- FF-1429 - Updated NSubstitute to 4.4.0
- FF-3881 - Updated DotNet SDK to 6.0.302
- FF-1429 - Updated FunFair.Test.Common to 6.0.1.1951
- FF-1429 - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.7
- FF-1429 - Updated xunit.analyzers to 1.0.0
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.43.0.51858
- FF-3881 - Updated DotNet SDK to 6.0.400
- FF-1429 - Updated NuGet to 6.3.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.3.44
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.44.0.52574
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.3.1
- FF-1429 - Updated SecurityCodeScan.VS2019 to 5.6.7
- FF-1429 - Updated FunFair.CodeAnalysis to 5.9.0.1493
- Added DOTNET_SDK_ALLOW_PRE_RELEASE environment variable override to allow pre-release versions

## [6.0.0] - 2022-07-05
### Added
- Pre-compiled json parsing
### Changed
- FF-1429 - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.5
- FF-1429 - Updated Roslynator.Analyzers to 4.1.1
- FF-1429 - Updated SecurityCodeScan.VS2019 to 5.6.3
- FF-1429 - Updated NuGet to 6.2.1
- FF-3881 - Updated DotNet SDK to 6.0.301
- FF-1429 - Updated FunFair.CodeAnalysis to 5.8.3.1353
- FF-1429 - Updated NonBlocking to 2.1.0
- FF-1429 - Updated Meziantou.Analyzer to 1.0.704
- FF-1429 - Updated FunFair.Test.Common to 5.9.10.1914
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.41.0.50478
### Removed
- Support for Dotnet 5.0 builds

## [3.9.2] - 2022-05-18
### Added
- Using Microsoft.AspNetCore.Authentication.JwtBearer package should include System.IdentityModel.Tokens.Jwt
- Enabled AOT Compilation
- Configurable XMLDOC comment requirements.
### Changed
- FF-1429 - Updated NSubstitute to 4.3.0
- FF-1429 - Updated coverlet to 3.1.2
- FF-1429 - Updated FunFair.CodeAnalysis to 5.8.1.1203
- FF-1429 - Updated NuGet to 6.1.0
- FF-1429 - Updated TeamCity.VSTest.TestAdapter to 1.0.36
- FF-1429 - Updated SecurityCodeScan.VS2019 to 5.6.2
- FF-1429 - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.2
- FF-1429 - Updated NonBlocking to 2.0.0
- FF-1429 - Updated FunFair.Test.Common to 5.9.4.1729
- FF-1429 - Updated Roslynator.Analyzers to 4.1.0
- FF-1429 - Updated Meziantou.Analyzer to 1.0.701
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.38.0.46746
- FF-1429 - Updated xunit.runner.visualstudio to 2.4.5
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.2.32
- FF-1429 - Updated AsyncFixer to 1.6.0
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.2.0
- FF-3881 - Updated DotNet SDK to 6.0.300

## [3.9.1] - 2021-12-17
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.33.0.40503
- FF-1429 - Updated TeamCity.VSTest.TestAdapter to 1.0.30
- FF-1429 - Updated FunFair.Test.Common to 5.7.2.1514
- FF-3881 - Updated DotNet SDK to 6.0.101
- Obsoleted package message where its been obsoleted with an SDK reference

## [3.9.0] - 2021-12-03
### Added
- Check that packable libraries do not depend on non-packable libraries.
### Changed
- FF-1429 - Updated Roslynator.Analyzers to 3.3.0
- FF-1429 - Updated FunFair.Test.Common to 5.7.0.1478
- FF-1429 - Updated TeamCity.VSTest.TestAdapter to 1.0.29
- FF-1429 - Updated FunFair.CodeAnalysis to 5.7.3.1052

## [3.8.0] - 2021-11-22
### Added
- Check to see if web.config transforms are enabled for web library projects
- Check to see if Neutral Resources Language is set properly
- Check to see if Package Validation is set properly on packable projects
- Checks to see if the Validate executable references match property is set on publishable projects.
- Checks to see if the implicit usings property is set on publishable projects.
### Changed
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.0.64
- FF-1429 - Updated to Dotnet SDK 5.0.403
- FF-1429 - Updated FunFair.Test.Common to 5.6.4.1351
- FF-1429 - Updated NuGet to 6.0.0
- FF-1429 - Updated FunFair.CodeAnalysis to 5.7.0.995
- FF-1429 - Updated NSubstitute.Analyzers.CSharp to 1.0.15
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.32.0.39516
- FF-3856 - Updated to DotNet 6.0 with DotNet 5.0 fallback

## [3.7.0] - 2021-11-08
### Added
- Check for explicitly removed classes from project
### Changed
- FF-1429 - Updated FunFair.CodeAnalysis to 5.6.1.965
- FF-1429 - Updated FunFair.Test.Common to 5.6.3.1339

## [3.6.0] - 2021-11-02
### Added
- Check that NSubstitute is used not Moq
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.30.0.37606
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 17.0.0
- FF-1429 - Updated FunFair.CodeAnalysis to 5.6.0.956

## [3.5.0] - 2021-09-24
### Added
- Check that Microsoft.VisualStudio.Threading is not used.
### Changed
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 16.11.0
- FF-1429 - Updated NuGet to 5.11.0
- FF-1429 - Updated Roslynator.Analyzers to 3.2.2
- FF-1429 - Updated FunFair.CodeAnalysis to 5.4.0.915
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.28.0.36354
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.29.0.36737
- FF-1429 - Updated FunFair.CodeAnalysis to 5.5.0.926
- FF-1429 - Updated TeamCity.VSTest.TestAdapter to 1.0.27
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.0.63

## [3.4.0] - 2021-08-12
### Added
- Check for RuntimeIdentifiers being set on anything that is publishable.
### Changed
- FF-1429 - Updated coverlet to 3.1.0
- FF-1429 - Updated FunFair.CodeAnalysis to 5.2.4.854
- FF-1429 - Updated FunFair.Test.Common to 5.5.0.1192
- FF-1429 - Updated FunFair.Test.Common to 5.5.0.1195
- FF-1429 - Updated FunFair.CodeAnalysis to 5.2.5.870
- FF-1429 - Updated FunFair.CodeAnalysis to 5.3.0.879
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.27.0.35380

## [3.3.0] - 2021-07-15
### Added
- Tests for IsPublishable
- Checks that test projects reference coverlet.collector and coverlet.msbuild
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.26.0.34506
- FF-1429 - Updated FunFair.CodeAnalysis to 5.2.3.837
- FF-1429 - Updated Microsoft.Extensions to 5.0.2
- FF-1429 - Updated TeamCity.VSTest.TestAdapter to 1.0.26

## [3.2.1] - 2021-07-07
### Added
- Checks for metadata on packable projects - Description, RepositoryUrl, PackageTags
- Checks for common metadata import on packable projects via DOTNET_PACK_PROJECT_METADATA_IMPORT environment variable
### Changed
- FF-1429 - Updated Roslynator.Analyzers to 3.2.0
- FF-1429 - Updated NuGet to 5.10.0
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.25.0.33663
- FF-1429 - Updated FunFair.Test.Common to 5.4.0.1031
- FF-1429 - Updated FunFair.CodeAnalysis to 5.2.1.809

## [3.2.0] - 2021-06-11
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.24.0.32949
- Corrected paths on linux
- SET SOLUTION_FILENAME environment variable when running under Teamcity

## [3.1.0] - 2021-06-03
### Changed
- FF-1429 - Updated coverlet to 3.0.3
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 16.9.1
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.19.0.28253
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.9.54
- FF-1429 - Updated NuGet to 5.9.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.9.60
- FF-1429 - Updated FunFair.Test.Common to 5.1.2.864
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.20.0.28934
- FF-1429 - Updated FunFair.Test.Common to 5.2.0.886
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 16.9.4
- FF-1429 - Updated FunFair.Test.Common to 5.3.0.920
- FF-1429 - Updated NuGet to 5.9.1
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.21.0.30542
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.22.0.31243
- FF-1429 - Updated FunFair.CodeAnalysis to 5.2.0.740
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.23.0.32424
- FF-1429 - Updated Microsoft.NET.Test.Sdk to 16.10.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.10.56

## [2.3.0] - 2021-02-17
### Added
- Checks to see that projects that are packed to nuget packages do not reference *.All packages
### Changed
- FF-1429 - Updated TeamCity.VSTest.TestAdapter to 1.0.25

## [2.2.0] - 2021-02-12
### Added
- Changed global.json rollForward policy
### Changed
- FF-1429 - Updated Roslynator.Analyzers to 3.1.0
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.18.0.27296
- FF-1429 - Updated FunFair.CodeAnalysis to 5.1.0.658

## [2.1.0] - 2021-01-27
### Added
- Force use of abstrations package for Microsoft.Extensions.Caching.Memory in non-exe's
- Added new Setting DOTNET_PACKABLE with options for NONE, ALL, LIBRARIES, LIBRARY_TOOL, TOOLS or a comma separated list of project names
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.15.0.24505
- FF-1429 - Updated Microsoft.Extensions to 5.0.1
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.16.0.25740
- FF-1429 - Updated FunFair.CodeAnalysis to 5.0.0.619
- FF-1429 - Updated AsyncFixer to 1.4.0
- FF-1429 - Updated AsyncFixer to 1.4.1
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.17.0.26580
- FF-1429 - Updated AsyncFixer to 1.5.1

## [2.0.0] - 2020-11-20
### Added
- Check that project exists when using project references.
- Check that a library does not depend on an executable.
- Check that Microsoft.CodeAnalysis.FxCopAnalyzers is not enabled for .net 5.0 targets
- Check that Microsoft.Extensions.Hosting is referenced as an abstractions package rather than a full package
### Changed
- FF-1429 - Updated Microsoft.Extensions to 5.0.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.8.55
- FF-1429 - Updated FunFair.CodeAnalysis to 1.15.0.542
- FF-1429 - Updated Microsoft.CodeAnalysis.FxCopAnalyzers to 3.3.1
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.8.51
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.8.50
- FF-1429 - Updated FunFair.CodeAnalysis to 1.15.0.518
- Converted to .NET 5.0

## [1.19.0] - 2020-11-10
### Added
- Check that project exists when using project references.
- Check that a library does not depend on an executable.
- Check that Microsoft.CodeAnalysis.FxCopAnalyzers is not enabled for .net 5.0 targets
### Changed
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.8.55
- FF-1429 - Updated FunFair.CodeAnalysis to 1.15.0.542
- FF-1429 - Updated Microsoft.CodeAnalysis.FxCopAnalyzers to 3.3.1
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.8.51
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.8.50
- FF-1429 - Updated FunFair.CodeAnalysis to 1.15.0.518

## [1.18.0] - 2020-10-14
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.14.0.22654
- FF-1429 - Updated FunFair.CodeAnalysis to 1.14.0.468
- FF-1429 - Updated FunFair.CodeAnalysis to 1.13.0.452
- FF-2930 - Updated to .net core 3.1.403

## [1.17.0] - 2020-09-25
### Added
- Check for missing projects in solution.
- Check for extra projects that aren't in the solution.
### Changed
- FF-1429 - Updated FunFair.CodeAnalysis to 1.12.0.445
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.13.1.21947

## [1.16.0] - 2020-09-16
### Added
- Checks that DocumentationFile is defined in a ways that it doesn't contain things that change on a per .net core version basis.

## [1.15.0] - 2020-09-15
### Added
- Checks for unexpected use of ToString where it would output the class name rather than a readable per instance value.
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.13.0.21683

## [1.14.0] - 2020-09-09
### Changed
- FF-2830 - Update all the .NET components to .NET Core 3.1.402
- FF-1429 - Updated FunFair.CodeAnalysis to 1.11.0.424
- FF-1429 - Updated Roslynator.Analyzers to 3.0.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.7.56
- FF-1429 - Updated FunFair.CodeAnalysis to 1.10.0.414
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.12.0.21095
- FF-1429 - Updated FunFair.CodeAnalysis to 1.9.0.394

## [1.13.0] - 2020-08-12
### Changed
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.11.0.20529
- FF-1429 - Updated Microsoft.CodeAnalysis.FxCopAnalyzers to 3.3.0
- FF-1429 - Updated Microsoft.VisualStudio.Threading.Analyzers to 16.7.54
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.10.0.19839
- FF-2759 - Updated to .net core 3.1.401

## [1.12.0] - 2020-07-20
### Changed
- FF-1429 - Updated FunFair.CodeAnalysis to 1.8.0.375
- FF-1429 - Updated FunFair.CodeAnalysis to 1.7.2.364
- FF-1429 - Updated FunFair.CodeAnalysis to 1.7.1.352
- FF-1429 - Updated FunFair.CodeAnalysis to 1.7.0.347
- FF-1429 - Updated FunFair.CodeAnalysis to 1.6.0.343
- FF-1429 - Updated FunFair.CodeAnalysis to 1.6.0.339
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.9.0.19135
- FF-1429 - Updated FunFair.CodeAnalysis to 1.5.0.314
- FF-2652 - Update all the .NET components to .NET Core 3.1.302

## [1.11.0] - 2020-06-18
### Changed
- FF-2488 - Updated packages and global.json to net core 3.1.301
- FF-1429 - Updated SonarAnalyzer.CSharp to 8.8.0.18411
- FF-1429 - Updated AsyncFixer to 1.3.0
- FF-1429 - Updated AsyncFixer to 1.1.8
- FF-2386 - Update all the .NET components to .NET Core 3.1.202

## [1.10.0] - 2020-04-27
### Added
- Explicit check for obsoleted packages (obsoleted between .net core 2.2 and .net net core 3.0)
- Explicit check for global.json sdk rollForward policy
- Switched from being a nuget tool to being a dotnet tool
### Changed
- FF-2127 - upgrade dotnet core to 3.1.201
- List of explicitly allowed warnings in <NoWarn> section to remove all the nullable warning codes

## [1.9.0] - 2020-03-17
### Changed
- Additional check for Output type - must be present and either Exe or Library

## [1.8.0] - 2020-02-24
### Changed
- FF-1910 - updated to net core sdk 3.1.102

## [1.7.0] - 2020-02-14
### Changed
- Enabled additional async validation checks

## [1.6.0] - 2019-12-18

## [1.5.0] - 2019-12-12

## [1.4.0] - 2019-09-15
### Added
- Added additional tests for analysers.
### Changed
- FF-950 - Updated to .net core 2.2.402

## [1.3.0] - 2019-07-12
### Changed
- FF-864 - Update to VS2019 and .net core SDK 2.2.6 SDK 2.2.301

## [1.2.0] - 2019-05-15
### Changed
- Updated to .net core 2.2

## [1.1.0] - 2019-02-15
### Changed
- Updated to .net core 2.2

## [1.0.0]
### Changed
- Updated FxCop version to 2.6.2
- Updated .net core 2.1 to latest LTS version