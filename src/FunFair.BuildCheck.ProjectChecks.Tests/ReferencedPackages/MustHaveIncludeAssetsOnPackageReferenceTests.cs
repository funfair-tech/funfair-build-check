using System;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.ReferencedPackages;

public sealed class MustHaveIncludeAssetsOnPackageReferenceTests : TestBase
{
    // EventIds from MustHaveIncludeAssetsOnPackageReferenceLoggingExtensions.
    private const int EVENT_ID_MISSING_INCLUDE_ASSETS = 0;
    private const int EVENT_ID_INCLUDE_ASSETS_DOES_NOT_MATCH = 1;

    [Theory]
    // Correct default value.
    [InlineData("<PackageReference Include=\"SomePackage\" Version=\"1.0.0\" IncludeAssets=\"compile;runtime\" />")]
    // Comparison is order-independent: "runtime;compile" is equivalent to "compile;runtime".
    [InlineData("<PackageReference Include=\"SomePackage\" Version=\"1.0.0\" IncludeAssets=\"runtime;compile\" />")]
    // IncludeAssets declared as a child element rather than an attribute is honoured too.
    [InlineData(
        "<PackageReference Include=\"SomePackage\" Version=\"1.0.0\"><IncludeAssets>compile;runtime</IncludeAssets></PackageReference>"
    )]
    // PrivateAssets="All" + ExcludeAssets="runtime" together mark this as an analyzer-style
    // reference, exempt from the IncludeAssets policy even with no IncludeAssets present.
    [InlineData(
        "<PackageReference Include=\"SomeAnalyzer\" Version=\"1.0.0\" PrivateAssets=\"All\" ExcludeAssets=\"runtime\" />"
    )]
    // The exemption attributes are order-independent, case-insensitive sets: a multi-token
    // ExcludeAssets that includes "runtime", or one that is "all", is still recognised as exempt.
    [InlineData(
        "<PackageReference Include=\"SomeAnalyzer\" Version=\"1.0.0\" PrivateAssets=\"All\" ExcludeAssets=\"runtime;build\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"SomeAnalyzer\" Version=\"1.0.0\" PrivateAssets=\"All\" ExcludeAssets=\"all\" />"
    )]
    // Per-package override: this package requires "all" rather than the default value.
    [InlineData("<PackageReference Include=\"xunit.v3.aot.mtp-v2\" Version=\"4.0.0\" IncludeAssets=\"all\" />")]
    [InlineData("<PackageReference Include=\"LibGit2Sharp\" Version=\"1.0.0\" IncludeAssets=\"all\" />")]
    [InlineData(
        "<PackageReference Include=\"System.Reactive\" Version=\"6.0.0\" IncludeAssets=\"compile;runtime;analyzers\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"Microsoft.CodeAnalysis.CSharp\" Version=\"5.9.0\" IncludeAssets=\"compile;runtime;build;buildTransitive\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"Microsoft.CodeAnalysis.CSharp.Workspaces\" Version=\"5.9.0\" IncludeAssets=\"compile;runtime;build;buildTransitive\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"Microsoft.NET.Test.Sdk\" Version=\"18.9.0\" IncludeAssets=\"compile;runtime;build;buildTransitive\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"Serilog\" Version=\"4.2.0\" IncludeAssets=\"compile;runtime;build;buildTransitive\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"ErikEJ.DacFX.SqlServer.Rules\" Version=\"5.0.0\" PrivateAssets=\"all\" IncludeAssets=\"runtime;build;native;contentfiles;analyzers;buildTransitive\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"ErikEJ.DacFX.TSQLSmellSCA\" Version=\"4.2.0\" PrivateAssets=\"all\" IncludeAssets=\"runtime;build;native;contentfiles;analyzers;buildTransitive\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"BenchmarkDotNet\" Version=\"0.16.0\" IncludeAssets=\"compile;runtime;buildTransitive\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"Microsoft.Extensions.Configuration.Binder\" Version=\"10.0.13\" IncludeAssets=\"compile;runtime;analyzers;build;buildTransitive\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"Microsoft.Extensions.Http.Resilience\" Version=\"10.0.0\" IncludeAssets=\"compile;runtime;buildTransitive\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"Microsoft.Extensions.Telemetry.Abstractions\" Version=\"10.0.0\" IncludeAssets=\"compile;runtime;analyzers;buildTransitive\" />"
    )]
    // Override comparison is an order-independent, case-insensitive set match.
    [InlineData(
        "<PackageReference Include=\"Microsoft.Extensions.Configuration.Binder\" Version=\"10.0.13\" IncludeAssets=\"buildTransitive;Build;analyzers;runtime;compile\" />"
    )]
    // Prefix override: the SkiaSharp/HarfBuzzSharp native asset families need "native" too.
    [InlineData(
        "<PackageReference Include=\"SkiaSharp.NativeAssets.Linux\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime;native\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"SkiaSharp.NativeAssets.Linux.NoDependencies\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime;native\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"SkiaSharp.NativeAssets.Win32\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime;native\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"SkiaSharp.NativeAssets.macOS\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime;native\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"HarfBuzzSharp.NativeAssets.Linux\" Version=\"8.3.1\" IncludeAssets=\"compile;runtime;native\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"SkiaSharp.NativeAssets.Foo\" Version=\"3.119.0\" IncludeAssets=\"native;runtime;compile\" />"
    )]
    // The base packages are not in the native asset families and keep the default.
    [InlineData("<PackageReference Include=\"SkiaSharp\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime\" />")]
    [InlineData("<PackageReference Include=\"HarfBuzzSharp\" Version=\"8.3.1\" IncludeAssets=\"compile;runtime\" />")]
    public async Task WhenPackageReferenceMatchesPolicyNoErrorIsLoggedAsync(string packageReferenceXml)
    {
        CapturedLogEntry[] entries = await this.RunCheckAsync(packageReferenceXml);

        Assert.DoesNotContain(collection: entries, filter: e => e.Level == LogLevel.Error);
    }

    [Theory]
    // Missing IncludeAssets entirely.
    [InlineData("<PackageReference Include=\"SomePackage\" Version=\"1.0.0\" />")]
    // Whitespace-only IncludeAssets is treated the same as missing.
    [InlineData("<PackageReference Include=\"SomePackage\" Version=\"1.0.0\" IncludeAssets=\"  \" />")]
    // Only one of the two exemption attributes is present, so the package is still checked
    // and, with no IncludeAssets present, is reported as missing rather than exempt.
    [InlineData("<PackageReference Include=\"SomePackage\" Version=\"1.0.0\" PrivateAssets=\"All\" />")]
    [InlineData("<PackageReference Include=\"SomePackage\" Version=\"1.0.0\" ExcludeAssets=\"runtime\" />")]
    public async Task WhenPackageReferenceIsMissingIncludeAssetsErrorIsLoggedAsync(string packageReferenceXml)
    {
        CapturedLogEntry[] entries = await this.RunCheckAsync(packageReferenceXml);

        Assert.Contains(entries, e => e.Level == LogLevel.Error && e.EventId.Id == EVENT_ID_MISSING_INCLUDE_ASSETS);
    }

    [Fact]
    public async Task WhenPackageWithOverrideIsMissingIncludeAssetsErrorReportsOverrideValueAsync()
    {
        CapturedLogEntry[] entries = await this.RunCheckAsync(
            "<PackageReference Include=\"Microsoft.Extensions.Configuration.Binder\" Version=\"10.0.13\" />"
        );

        Assert.Contains(entries, e =>
            e.Level == LogLevel.Error
            && e.EventId.Id == EVENT_ID_MISSING_INCLUDE_ASSETS
            && e.Message.Contains(
                value: "(expected compile;runtime;analyzers;build;buildTransitive)",
                comparisonType: StringComparison.Ordinal
            )
        );
    }

    [Fact]
    public async Task WhenPackageWithPrefixOverrideIsMissingIncludeAssetsErrorReportsOverrideValueAsync()
    {
        CapturedLogEntry[] entries = await this.RunCheckAsync(
            "<PackageReference Include=\"SkiaSharp.NativeAssets.Linux\" Version=\"3.119.0\" />"
        );

        Assert.Contains(entries, e =>
            e.Level == LogLevel.Error
            && e.EventId.Id == EVENT_ID_MISSING_INCLUDE_ASSETS
            && e.Message.Contains(value: "(expected compile;runtime;native)", comparisonType: StringComparison.Ordinal)
        );
    }

    [Theory]
    // Wrong default value.
    [InlineData("<PackageReference Include=\"SomePackage\" Version=\"1.0.0\" IncludeAssets=\"all\" />")]
    // "compile;runtime" is the wrong value for packages with an "all" override.
    [InlineData(
        "<PackageReference Include=\"xunit.v3.aot.mtp-v2\" Version=\"4.0.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    [InlineData("<PackageReference Include=\"LibGit2Sharp\" Version=\"1.0.0\" IncludeAssets=\"compile;runtime\" />")]
    // "compile;runtime" is the wrong value for System.Reactive; it also needs "analyzers".
    [InlineData("<PackageReference Include=\"System.Reactive\" Version=\"6.0.0\" IncludeAssets=\"compile;runtime\" />")]
    // "compile;runtime" is the wrong value for Microsoft.CodeAnalysis.CSharp[.Workspaces]; it also
    // needs "build;buildTransitive" to keep the RS10xx Roslyn-analyzer-usage-correctness rules wired in.
    [InlineData(
        "<PackageReference Include=\"Microsoft.CodeAnalysis.CSharp\" Version=\"5.9.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"Microsoft.CodeAnalysis.CSharp.Workspaces\" Version=\"5.9.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    // "compile;runtime" is the wrong value for Microsoft.NET.Test.Sdk; it also needs
    // "build;buildTransitive" to keep its TestHost/CodeCoverage targets wired in.
    [InlineData(
        "<PackageReference Include=\"Microsoft.NET.Test.Sdk\" Version=\"18.9.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    // "compile;runtime" is the wrong value for Serilog; it also needs "build;buildTransitive" to
    // keep its NativeAOT trim-safety fix (serilog/serilog#2194) wired in.
    [InlineData("<PackageReference Include=\"Serilog\" Version=\"4.2.0\" IncludeAssets=\"compile;runtime\" />")]
    // "compile;runtime" is the wrong value for the DacPac analyzer packages; they need
    // "runtime;build;native;contentfiles;analyzers;buildtransitive" to keep their SQL analyzers active.
    [InlineData(
        "<PackageReference Include=\"ErikEJ.DacFX.SqlServer.Rules\" Version=\"5.0.0\" PrivateAssets=\"all\" IncludeAssets=\"compile;runtime\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"ErikEJ.DacFX.TSQLSmellSCA\" Version=\"4.2.0\" PrivateAssets=\"all\" IncludeAssets=\"compile;runtime\" />"
    )]
    // "compile;runtime" is the wrong value for BenchmarkDotNet; it also needs "buildTransitive" to
    // keep the build step that applies NoInlining to [Benchmark] methods wired in.
    [InlineData(
        "<PackageReference Include=\"BenchmarkDotNet\" Version=\"0.16.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    // "compile;runtime" is the wrong value for Microsoft.Extensions.Configuration.Binder; it also needs
    // "analyzers;build;buildTransitive" to keep its configuration binding source generator wired in.
    [InlineData(
        "<PackageReference Include=\"Microsoft.Extensions.Configuration.Binder\" Version=\"10.0.13\" IncludeAssets=\"compile;runtime\" />"
    )]
    // "compile;runtime" is the wrong value for Microsoft.Extensions.Http.Resilience; it also needs
    // "buildTransitive" to keep the transitively referenced Microsoft.Extensions.Telemetry.Abstractions
    // targets wired in, which remove the stock LoggerMessage generator and so avoid CS0757 duplicates.
    [InlineData(
        "<PackageReference Include=\"Microsoft.Extensions.Http.Resilience\" Version=\"10.0.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    // "compile;runtime" is the wrong value for Microsoft.Extensions.Telemetry.Abstractions; it also needs
    // "buildTransitive" for the targets that remove the stock LoggerMessage generator (avoiding CS0757)
    // and "analyzers" for the replacement logging generator the package ships.
    [InlineData(
        "<PackageReference Include=\"Microsoft.Extensions.Telemetry.Abstractions\" Version=\"10.0.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"Microsoft.Extensions.Telemetry.Abstractions\" Version=\"10.0.0\" IncludeAssets=\"compile;runtime;buildTransitive\" />"
    )]
    // "compile;runtime" is the wrong value for the SkiaSharp/HarfBuzzSharp native asset packages;
    // their libraries are only under runtimes/{rid}/native, so they also need "native".
    [InlineData(
        "<PackageReference Include=\"SkiaSharp.NativeAssets.Linux\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"SkiaSharp.NativeAssets.Linux.NoDependencies\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"SkiaSharp.NativeAssets.Win32\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"SkiaSharp.NativeAssets.macOS\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"HarfBuzzSharp.NativeAssets.Linux\" Version=\"8.3.1\" IncludeAssets=\"compile;runtime\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"SkiaSharp.NativeAssets.Foo\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime\" />"
    )]
    // The default is not widened: an unrelated package with "native" added is still wrong.
    [InlineData(
        "<PackageReference Include=\"SkiaSharp\" Version=\"3.119.0\" IncludeAssets=\"compile;runtime;native\" />"
    )]
    [InlineData(
        "<PackageReference Include=\"SomePackage\" Version=\"1.0.0\" IncludeAssets=\"compile;runtime;native\" />"
    )]
    public async Task WhenPackageReferenceHasWrongIncludeAssetsErrorIsLoggedAsync(string packageReferenceXml)
    {
        CapturedLogEntry[] entries = await this.RunCheckAsync(packageReferenceXml);

        Assert.Contains(entries, e =>
            e.Level == LogLevel.Error && e.EventId.Id == EVENT_ID_INCLUDE_ASSETS_DOES_NOT_MATCH
        );
    }

    private async ValueTask<CapturedLogEntry[]> RunCheckAsync(string packageReferenceXml)
    {
        XmlDocument doc = new();
        doc.LoadXml($"<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup>{packageReferenceXml}</ItemGroup></Project>");
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<MustHaveIncludeAssetsOnPackageReference> logger = new();
        MustHaveIncludeAssetsOnPackageReference check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        return [.. logger.Entries];
    }
}
