using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public static class PackageIncludeAssetsOverrides
{
    // Per-package overrides of the default expected IncludeAssets value.
    // Entries must ALWAYS be kept sorted alphabetically by package name.
    public static readonly IReadOnlyDictionary<string, string> Values = new Dictionary<string, string>(
        StringComparer.OrdinalIgnoreCase
    )
    {
        ["BenchmarkDotNet"] = "compile;runtime;buildTransitive",
        ["ErikEJ.DacFX.SqlServer.Rules"] = "runtime;build;native;contentfiles;analyzers;buildTransitive",
        ["ErikEJ.DacFX.TSQLSmellSCA"] = "runtime;build;native;contentfiles;analyzers;buildTransitive",
        ["LibGit2Sharp"] = "all",
        ["Microsoft.CodeAnalysis.CSharp"] = "compile;runtime;build;buildTransitive",
        ["Microsoft.CodeAnalysis.CSharp.Workspaces"] = "compile;runtime;build;buildTransitive",
        ["Microsoft.Extensions.Configuration.Binder"] = "compile;runtime;analyzers;build;buildTransitive",
        ["Microsoft.Extensions.Http.Resilience"] = "compile;runtime;buildTransitive",
        ["Microsoft.Extensions.Telemetry.Abstractions"] = "compile;runtime;analyzers;buildTransitive",
        ["Microsoft.NET.Test.Sdk"] = "compile;runtime;build;buildTransitive",
        ["Serilog"] = "compile;runtime;build;buildTransitive",
        ["System.Reactive"] = "compile;runtime;analyzers",
        ["xunit.v3.aot.mtp-v2"] = "all",
    };

    // Overrides for whole package families, matched on the start of the package name; exact
    // entries in Values take precedence. The native asset packages ship their libraries only
    // under runtimes/{rid}/native, so without "native" nothing is delivered at runtime.
    // Entries must ALWAYS be kept sorted alphabetically by prefix.
    public static readonly IReadOnlyDictionary<string, string> Prefixes = new Dictionary<string, string>(
        StringComparer.OrdinalIgnoreCase
    )
    {
        ["HarfBuzzSharp.NativeAssets."] = "compile;runtime;native",
        ["SkiaSharp.NativeAssets."] = "compile;runtime;native",
    };

    public static bool TryGetExpected(string packageId, [NotNullWhen(true)] out string? expected)
    {
        if (Values.TryGetValue(key: packageId, value: out expected))
        {
            return true;
        }

        foreach ((string prefix, string value) in Prefixes)
        {
            if (packageId.StartsWith(value: prefix, comparisonType: StringComparison.OrdinalIgnoreCase))
            {
                expected = value;

                return true;
            }
        }

        expected = null;

        return false;
    }
}
