using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.ReferencedPackages;

public sealed class MustNotDowngradeGlobalConfigTests : TestBase
{
    private const string EmptyProject = "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>";

    private async ValueTask<IReadOnlyList<CapturedLogEntry>> RunGlobalConfigAsync(TempRepository repo)
    {
        CapturingLogger<MustNotDowngradeGlobalConfig> logger = new();
        MustNotDowngradeGlobalConfig check = new(logger);

        await check.CheckAsync(project: repo.Project(EmptyProject), cancellationToken: this.CancellationToken());

        return logger.Entries;
    }

    [Theory]
    [InlineData("none")]
    [InlineData("silent")]
    [InlineData("suggestion")]
    [InlineData("None")]
    public async Task WhenNonRootGlobalConfigDowngradesRuleErrorIsLoggedAsync(string severity)
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(
            relativePath: "src/Project/weak.globalconfig",
            content: "is_global = true\n\n# comment\ndotnet_diagnostic.CA1000.severity = " + severity + "\n"
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunGlobalConfigAsync(repo);

        Assert.Contains(entries, e =>
            e.Level == LogLevel.Error
            && e.Message.Contains(value: file, StringComparison.Ordinal)
            && e.Message.Contains(value: "CA1000", StringComparison.Ordinal)
            && e.Message.Contains(value: "(4)", StringComparison.Ordinal)
        );
    }

    [Fact]
    public async Task WhenAncestorGlobalConfigBelowRootDowngradesRuleErrorIsLoggedAsync()
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(
            relativePath: "src/.globalconfig",
            content: "dotnet_diagnostic.IDE0005.severity=none\n"
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunGlobalConfigAsync(repo);

        Assert.Contains(entries, e =>
            e.Level == LogLevel.Error && e.Message.Contains(value: file, StringComparison.Ordinal)
        );
    }

    [Fact]
    public async Task WhenRootGlobalConfigDowngradesRuleNoErrorIsLoggedAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: ".globalconfig", content: "dotnet_diagnostic.CA1000.severity = none\n");

        IReadOnlyList<CapturedLogEntry> entries = await this.RunGlobalConfigAsync(repo);

        Assert.DoesNotContain(collection: entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenGlobalConfigKeepsRulesAtWarningOrAboveNoErrorIsLoggedAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(
            relativePath: "src/Project/strict.globalconfig",
            content: "dotnet_diagnostic.CA1000.severity = error\ndotnet_diagnostic.CA1001.severity = warning\n# dotnet_diagnostic.CA1002.severity = none\n"
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunGlobalConfigAsync(repo);

        Assert.DoesNotContain(collection: entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenGlobalConfigIsInObjFolderNoErrorIsLoggedAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(
            relativePath: "src/Project/obj/generated.globalconfig",
            content: "dotnet_diagnostic.CA1000.severity = none\n"
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunGlobalConfigAsync(repo);

        Assert.DoesNotContain(collection: entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenSameGlobalConfigIsSeenByTwoProjectsItIsReportedOnceAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: "src/.globalconfig", content: "dotnet_diagnostic.IDE0005.severity=none\n");
        CapturingLogger<MustNotDowngradeGlobalConfig> logger = new();
        MustNotDowngradeGlobalConfig check = new(logger);

        await check.CheckAsync(project: repo.Project(EmptyProject), cancellationToken: this.CancellationToken());
        await check.CheckAsync(project: repo.Project(EmptyProject), cancellationToken: this.CancellationToken());

        Assert.Single(collection: logger.Entries, predicate: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenProjectFolderDoesNotExistGlobalConfigCheckLogsNothingAsync()
    {
        CapturingLogger<MustNotDowngradeGlobalConfig> logger = new();
        MustNotDowngradeGlobalConfig check = new(logger);
        System.Xml.XmlDocument doc = new();
        doc.LoadXml(EmptyProject);

        await check.CheckAsync(
            project: new(Name: "Test", Folder: "/does/not/exist", CsProjXml: doc),
            cancellationToken: this.CancellationToken()
        );

        Assert.Empty(logger.Entries);
    }
}
