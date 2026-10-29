using System;
using System.Collections.Generic;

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
}
