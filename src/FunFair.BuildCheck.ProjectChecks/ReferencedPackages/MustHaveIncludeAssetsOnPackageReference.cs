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
    private const string DEFAULT_INCLUDE_ASSETS = "compile;runtime";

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

        return ProjectValueHelpers.HasPrivateAssetsAll(privateAssets)
            && ProjectValueHelpers.ExcludesRuntimeAssets(excludeAssets);
    }

    private static string GetExpectedIncludeAssets(string packageId)
    {
        return PackageIncludeAssetsOverrides.Values.GetValueOrDefault(packageId, DEFAULT_INCLUDE_ASSETS);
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
