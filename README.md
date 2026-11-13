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

## Build Status

| Branch  | Status                                                                                                                                                                                                                                              |
|---------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| main    | [![Build: Pre-Release](https://github.com/funfair-tech/funfair-build-check/actions/workflows/build-and-publish-pre-release.yml/badge.svg)](https://github.com/funfair-tech/funfair-build-check/actions/workflows/build-and-publish-pre-release.yml) |
| release | [![Build: Release](https://github.com/funfair-tech/funfair-build-check/actions/workflows/build-and-publish-release.yml/badge.svg)](https://github.com/funfair-tech/funfair-build-check/actions/workflows/build-and-publish-release.yml)             |

## Changelog

View [changelog](CHANGELOG.md)
