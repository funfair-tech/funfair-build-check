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
        return PackageIncludeAssetsOverrides
            .Values.Concat(PackageIncludeAssetsOverrides.Prefixes)
            .Select(entry => new object[] { entry.Key, entry.Value });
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

        Assert.All(tokens, token =>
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

    [Fact]
    public void PrefixesAreSortedAlphabetically()
    {
        string[] prefixes = [.. PackageIncludeAssetsOverrides.Prefixes.Keys];
        string[] sorted = [.. prefixes.Order(StringComparer.OrdinalIgnoreCase)];

        Assert.Equal(expected: sorted, actual: prefixes);
    }

    [Fact]
    public void PrefixesEndWithPackageNameSeparator()
    {
        Assert.All(PackageIncludeAssetsOverrides.Prefixes.Keys, prefix =>
            Assert.EndsWith(expectedEndString: ".", actualString: prefix, comparisonType: StringComparison.Ordinal)
        );
    }

    [Theory]
    [InlineData("Serilog", "compile;runtime;build;buildTransitive")]
    [InlineData("serilog", "compile;runtime;build;buildTransitive")]
    [InlineData("SkiaSharp.NativeAssets.Linux", "compile;runtime;native")]
    [InlineData("skiasharp.nativeassets.linux.nodependencies", "compile;runtime;native")]
    [InlineData("HarfBuzzSharp.NativeAssets.Win32", "compile;runtime;native")]
    public static void TryGetExpectedFindsOverride(string packageId, string expected)
    {
        bool found = PackageIncludeAssetsOverrides.TryGetExpected(packageId: packageId, out string? actual);

        Assert.True(condition: found, userMessage: $"No override found for '{packageId}'");
        Assert.Equal(expected: expected, actual: actual);
    }

    [Theory]
    [InlineData("SomePackage")]
    [InlineData("SkiaSharp")]
    [InlineData("HarfBuzzSharp")]
    [InlineData("SkiaSharp.NativeAssets")]
    [InlineData("SkiaSharp.Views")]
    public static void TryGetExpectedReturnsFalseWhenNoOverride(string packageId)
    {
        bool found = PackageIncludeAssetsOverrides.TryGetExpected(packageId: packageId, out string? actual);

        Assert.False(condition: found, userMessage: $"Unexpected override found for '{packageId}'");
        Assert.Null(actual);
    }
}
