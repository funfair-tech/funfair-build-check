# Build Check

Build checking tool

## Usage

```shell
buildcheck -Solution D:\Source\Solution.slnx [-WarningAsErrors true|false] [-PreReleaseBuild true|false]
```

* `-Solution` - path to the `.sln` or `.slnx` file to check.
* `--self-test` - proves the tool can start: loads its runtime dependencies and builds its service provider
  without reading any repository files or using the network. Exits 0 on success, or 1 with a one-line reason
  on stderr. `-Solution` is not needed.
* `--help` or `-h` - prints the usage and exits 0.

## Checks

* All projects referenced in the solution exist on disk
* All project to project references exist on disk
* Props files a project imports must exist on disk (Error), with `$(SolutionDir)` resolved to the directory
  containing the solution being checked. This applies to the packable project import
  (`DOTNET_PACK_PROJECT_METADATA_IMPORT`), `$(SolutionDir)UnitTests.props` in test projects, and
  `$(SolutionDir)Analyzer.props`, `$(SolutionDir)NativeAot.props` and `$(SolutionDir)SourceGenerator.props`
  wherever they are imported. An `Exists(...)` condition on the import does not exempt it.
* Dotnet tool projects (`PackAsTool` set to `true`) must ship as native AOT, trimmed, per-RID packages (Error). They must set:
  * `PublishAot`, `IsAotCompatible`, `EnableTrimAnalyzer`, `EnableAotAnalyzer` and `PublishTrimmed` to `true`
  * `TrimMode` to `full`
  * `ToolPackageRuntimeIdentifiers` or `RuntimeIdentifiers` to a non-empty list of runtime identifiers
  * `IsTrimmable` must not be `false`

  A tool that cannot be published as native AOT (for example one built on Roslyn) can opt out by setting
  `BuildCheckAllowNonAotTool` to `true` together with a non-empty `BuildCheckAllowNonAotToolReason` explaining why;
  the opt-out without a reason is an error.

## Build Status

| Branch  | Status                                                                                                                                                                                                                                              |
|---------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| main    | [![Build: Pre-Release](https://github.com/funfair-tech/funfair-build-check/actions/workflows/build-and-publish-pre-release.yml/badge.svg)](https://github.com/funfair-tech/funfair-build-check/actions/workflows/build-and-publish-pre-release.yml) |
| release | [![Build: Release](https://github.com/funfair-tech/funfair-build-check/actions/workflows/build-and-publish-release.yml/badge.svg)](https://github.com/funfair-tech/funfair-build-check/actions/workflows/build-and-publish-release.yml)             |

## Changelog

View [changelog](CHANGELOG.md)
