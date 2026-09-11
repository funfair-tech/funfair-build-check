using System;
using System.Collections.Generic;
using System.Linq;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages;
using FunFair.Test.Common;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.ReferencedPackages;

public sealed class PackageIncludeAssetsOverridesTests : TestBase
{
    // The NuGet PackageReference IncludeAssets/ExcludeAssets/PrivateAssets vocabulary; see
    // https://learn.microsoft.com/en-us/nuget/consume-packages/package-references-in-project-files
    private static readonly IReadOnlySet<string> ValidAssetTokens = new HashSet<string>(
        StringComparer.OrdinalIgnoreCase
    )
    {
        "compile",
        "runtime",
        "build",
        "native",
        "contentfiles",
        "analyzers",
        "buildtransitive",
    };

    public static IEnumerable<object[]> Entries()
    {
        return PackageIncludeAssetsOverrides.Values.Select(entry => new object[] { entry.Key, entry.Value });
    }

    [Theory]
    [MemberData(nameof(Entries))]
    public void OverrideValueIsWellFormed(string packageId, string value)
    {
        if (StringComparer.OrdinalIgnoreCase.Equals(x: value, y: "all"))
        {
            return;
        }

        Assert.DoesNotContain(expectedSubstring: " ", actualString: value, comparisonType: StringComparison.Ordinal);

        string[] tokens = value.Split(';');

        Assert.All(
            tokens,
            token =>
                Assert.True(
                    ValidAssetTokens.Contains(token),
                    $"Package '{packageId}': '{token}' is not a valid NuGet asset name"
                )
        );

        Assert.Equal(expected: tokens.Length, actual: tokens.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Fact]
    public void PackageIdsAreSortedAlphabetically()
    {
        string[] packageIds = [.. PackageIncludeAssetsOverrides.Values.Keys];
        string[] sorted = [.. packageIds.Order(StringComparer.OrdinalIgnoreCase)];

        Assert.Equal(expected: sorted, actual: packageIds);
    }
}
