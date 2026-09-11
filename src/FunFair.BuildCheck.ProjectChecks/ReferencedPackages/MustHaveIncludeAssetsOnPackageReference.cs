using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.Models;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class MustHaveIncludeAssetsOnPackageReference : IProjectCheck
{
    private const string PACKAGE_PRIVATE_ASSETS = "All";
    private const string PACKAGE_EXCLUDE_ASSETS = "runtime";
    private const string DEFAULT_INCLUDE_ASSETS = "compile;runtime";

    // Per-package overrides of the default expected IncludeAssets value.
    // Entries must ALWAYS be kept sorted alphabetically by package name.
    private static readonly IReadOnlyDictionary<string, string> PackageIncludeAssetsOverrides = new Dictionary<
        string,
        string
    >(StringComparer.OrdinalIgnoreCase)
    {
        ["ErikEJ.DacFX.SqlServer.Rules"] = "runtime;build;native;contentfiles;analyzers;buildTransitive",
        ["ErikEJ.DacFX.TSQLSmellSCA"] = "runtime;build;native;contentfiles;analyzers;buildTransitive",
        ["LibGit2Sharp"] = "all",
        ["Microsoft.CodeAnalysis.CSharp"] = "compile;runtime;build;buildTransitive",
        ["Microsoft.CodeAnalysis.CSharp.Workspaces"] = "compile;runtime;build;buildTransitive",
        ["Microsoft.NET.Test.Sdk"] = "compile;runtime;build;buildTransitive",
        ["System.Reactive"] = "compile;runtime;analyzers",
        ["xunit.v3.aot.mtp-v2"] = "all",
    };

    private readonly ILogger<MustHaveIncludeAssetsOnPackageReference> _logger;

    public MustHaveIncludeAssetsOnPackageReference(ILogger<MustHaveIncludeAssetsOnPackageReference> logger)
    {
        this._logger = logger;
    }

    public ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        foreach (PackageReference package in project.ReferencedPackageElements(this._logger))
        {
            this.CheckPackageReference(projectName: project.Name, package: package);
        }

        return ValueTask.CompletedTask;
    }

    private void CheckPackageReference(string projectName, in PackageReference package)
    {
        if (IsAnalyzerPackage(package))
        {
            return;
        }

        string expected = GetExpectedIncludeAssets(package.Id);
        string? includeAssets = package.GetAttributeOrElement("IncludeAssets");

        if (string.IsNullOrWhiteSpace(includeAssets))
        {
            this._logger.MissingIncludeAssets(projectName: projectName, packageId: package.Id, expected: expected);

            return;
        }

        if (!MatchesExpected(actual: includeAssets, expected: expected))
        {
            this._logger.IncludeAssetsDoesNotMatchExpectedValue(
                projectName: projectName,
                packageId: package.Id,
                expected: expected,
                actual: includeAssets
            );
        }
    }

    private static bool IsAnalyzerPackage(in PackageReference package)
    {
        string? privateAssets = package.GetAttributeOrElement("PrivateAssets");
        string? excludeAssets = package.GetAttributeOrElement("ExcludeAssets");

        return !string.IsNullOrEmpty(privateAssets)
            && StringComparer.OrdinalIgnoreCase.Equals(x: privateAssets, y: PACKAGE_PRIVATE_ASSETS)
            && !string.IsNullOrEmpty(excludeAssets)
            && StringComparer.OrdinalIgnoreCase.Equals(x: excludeAssets, y: PACKAGE_EXCLUDE_ASSETS);
    }

    private static string GetExpectedIncludeAssets(string packageId)
    {
        return PackageIncludeAssetsOverrides.TryGetValue(key: packageId, out string? expected)
            ? expected
            : DEFAULT_INCLUDE_ASSETS;
    }

    private static bool MatchesExpected(string actual, string expected)
    {
        return ToAssetSet(actual).SetEquals(ToAssetSet(expected));
    }

    private static HashSet<string> ToAssetSet(string value)
    {
        return new HashSet<string>(
            value.Split(
                separator: ';',
                options: StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
            ),
            comparer: StringComparer.OrdinalIgnoreCase
        );
    }
}
