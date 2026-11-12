using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages;
using FunFair.BuildCheck.ProjectChecks.Settings;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.ReferencedPackages;

public sealed class ImportedFileChecksTests : TestBase
{
    private const string EmptyProject = "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>";

    private static string Props(string body)
    {
        return "<Project><PropertyGroup>" + body + "</PropertyGroup></Project>";
    }

    // ──────────────────────────────────────────────────────────────
    // MustNotDisableUnexpectedWarnings in imported files
    // ──────────────────────────────────────────────────────────────

    private async ValueTask<IReadOnlyList<CapturedLogEntry>> RunNoWarnAsync(TempRepository repo)
    {
        CapturingLogger<MustNotDisableUnexpectedWarnings> logger = new();
        MustNotDisableUnexpectedWarnings check = new(projectXmlLoader: TempRepository.Loader(), logger: logger);

        await check.CheckAsync(project: repo.Project(EmptyProject), cancellationToken: this.CancellationToken());

        return logger.Entries;
    }

    [Fact]
    public async Task WhenNoWarnIsInDirectoryBuildTargetsErrorNamesTheFileAsync()
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(
            relativePath: "Directory.Build.targets",
            content: Props("<NoWarn>CS0649</NoWarn>")
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunNoWarnAsync(repo);

        Assert.Contains(
            entries,
            e =>
                e.Level == LogLevel.Error
                && e.Message.Contains(value: file, StringComparison.Ordinal)
                && e.Message.Contains(value: "CS0649", StringComparison.Ordinal)
        );
    }

    [Fact]
    public async Task WhenNoWarnIsInDirectoryBuildPropsErrorNamesTheFileAsync()
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(
            relativePath: "src/Directory.Build.props",
            content: Props("<NoWarn>CS0649</NoWarn>")
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunNoWarnAsync(repo);

        Assert.Contains(
            entries,
            e => e.Level == LogLevel.Error && e.Message.Contains(value: file, StringComparison.Ordinal)
        );
    }

    [Fact]
    public async Task WhenNoWarnInDirectoryBuildIsAllowedNoErrorIsLoggedAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: "Directory.Build.props", content: Props("<NoWarn>1591</NoWarn>"));
        await repo.WriteAsync(
            relativePath: "Directory.Build.targets",
            content: "<Project><PropertyGroup Condition=\"'$(Configuration)'=='Debug'\"><NoWarn>$(NoWarn)</NoWarn></PropertyGroup></Project>"
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunNoWarnAsync(repo);

        Assert.DoesNotContain(collection: entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenNoWarnIsInConditionalGroupOfImportedFileErrorIsLoggedAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(
            relativePath: "Directory.Build.props",
            content: "<Project><PropertyGroup Condition=\"'$(Configuration)'=='Debug'\"><NoWarn>CS0649</NoWarn></PropertyGroup></Project>"
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunNoWarnAsync(repo);

        Assert.Contains(entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenNoWarnIsInImportedPropsErrorNamesTheFileAsync()
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(
            relativePath: "build/Shared.props",
            content: Props("<NoWarn>CS0649</NoWarn>")
        );
        await repo.WriteAsync(
            relativePath: "Directory.Build.props",
            content: "<Project><Import Project=\"$(MSBuildThisFileDirectory)build/Shared.props\" /></Project>"
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunNoWarnAsync(repo);

        Assert.Contains(
            entries,
            e => e.Level == LogLevel.Error && e.Message.Contains(value: file, StringComparison.Ordinal)
        );
    }

    [Fact]
    public async Task WhenProjectImportsLiteralRelativeFileErrorNamesTheFileAsync()
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(
            relativePath: "src/Shared.props",
            content: Props("<NoWarn>CS0649</NoWarn>")
        );
        CapturingLogger<MustNotDisableUnexpectedWarnings> logger = new();
        MustNotDisableUnexpectedWarnings check = new(projectXmlLoader: TempRepository.Loader(), logger: logger);

        await check.CheckAsync(
            project: repo.Project("<Project><Import Project=\"..\\Shared.props\" /></Project>"),
            cancellationToken: this.CancellationToken()
        );

        Assert.Contains(
            logger.Entries,
            e => e.Level == LogLevel.Error && e.Message.Contains(value: file, StringComparison.Ordinal)
        );
    }

    [Fact]
    public async Task WhenImportsAreCyclicTheyAreOnlyCheckedOnceAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(
            relativePath: "Directory.Build.props",
            content: "<Project><Import Project=\"A.props\" /></Project>"
        );
        await repo.WriteAsync(
            relativePath: "A.props",
            content: "<Project><Import Project=\"B.props\" /><PropertyGroup><NoWarn>CS0649</NoWarn></PropertyGroup></Project>"
        );
        await repo.WriteAsync(relativePath: "B.props", content: "<Project><Import Project=\"A.props\" /></Project>");

        IReadOnlyList<CapturedLogEntry> entries = await this.RunNoWarnAsync(repo);

        Assert.Single(collection: entries, predicate: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenImportIsOutsideTheRepositoryItIsIgnoredAsync()
    {
        using TempRepository repo = new();
        using TempRepository other = new();
        string outside = await other.WriteAsync(
            relativePath: "Outside.props",
            content: Props("<NoWarn>CS0649</NoWarn>")
        );
        await repo.WriteAsync(
            relativePath: "Directory.Build.props",
            content: "<Project><Import Project=\"" + outside + "\" /></Project>"
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunNoWarnAsync(repo);

        Assert.DoesNotContain(collection: entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenImportUsesUnknownPropertyItIsIgnoredAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(
            relativePath: "Directory.Build.props",
            content: "<Project><Import Project=\"$(Something)/A.props\" /></Project>"
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunNoWarnAsync(repo);

        Assert.DoesNotContain(collection: entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenWarningsNotAsErrorsIsInImportedFileErrorIsLoggedAsync()
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(
            relativePath: "Directory.Build.props",
            content: Props("<WarningsNotAsErrors>CS0649</WarningsNotAsErrors>")
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunNoWarnAsync(repo);

        Assert.Contains(
            entries,
            e =>
                e.Level == LogLevel.Error
                && e.Message.Contains(value: file, StringComparison.Ordinal)
                && e.Message.Contains(value: "WarningsNotAsErrors", StringComparison.Ordinal)
        );
    }

    [Fact]
    public async Task WhenImportedFileIsNotValidXmlItIsIgnoredAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: "Directory.Build.props", content: "<Project>");

        IReadOnlyList<CapturedLogEntry> entries = await this.RunNoWarnAsync(repo);

        Assert.DoesNotContain(collection: entries, filter: e => e.Level == LogLevel.Error);
    }

    // ──────────────────────────────────────────────────────────────
    // MustNotDisableAnalyzers
    // ──────────────────────────────────────────────────────────────

    private async ValueTask<IReadOnlyList<CapturedLogEntry>> RunAnalyzersAsync(TempRepository repo, string csproj)
    {
        CapturingLogger<MustNotDisableAnalyzers> logger = new();
        MustNotDisableAnalyzers check = new(projectXmlLoader: TempRepository.Loader(), logger: logger);

        await check.CheckAsync(project: repo.Project(csproj), cancellationToken: this.CancellationToken());

        return logger.Entries;
    }

    [Fact]
    public async Task WhenNothingDisablesAnalyzersNoErrorIsLoggedAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(
            relativePath: "Directory.Build.props",
            content: Props(
                "<RunAnalyzers>true</RunAnalyzers><WarningLevel>9999</WarningLevel><AnalysisLevel>latest</AnalysisLevel><AnalysisMode>AllEnabledByDefault</AnalysisMode>"
            )
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunAnalyzersAsync(repo: repo, csproj: EmptyProject);

        Assert.DoesNotContain(collection: entries, filter: e => e.Level == LogLevel.Error);
    }

    [Theory]
    [InlineData("<RunAnalyzers>false</RunAnalyzers>", "RunAnalyzers")]
    [InlineData("<RunAnalyzersDuringBuild>False</RunAnalyzersDuringBuild>", "RunAnalyzersDuringBuild")]
    [InlineData("<WarningLevel>3</WarningLevel>", "WarningLevel")]
    [InlineData("<AnalysisMode>None</AnalysisMode>", "AnalysisMode")]
    [InlineData("<AnalysisMode>Recommended</AnalysisMode>", "AnalysisMode")]
    [InlineData("<AnalysisLevel>none</AnalysisLevel>", "AnalysisLevel")]
    [InlineData("<AnalysisLevel>latest-minimum</AnalysisLevel>", "AnalysisLevel")]
    public async Task WhenCsProjDisablesAnalyzersErrorIsLoggedAsync(string property, string expected)
    {
        using TempRepository repo = new();

        IReadOnlyList<CapturedLogEntry> entries = await this.RunAnalyzersAsync(
            repo: repo,
            csproj: "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup>" + property + "</PropertyGroup></Project>"
        );

        Assert.Contains(
            entries,
            e => e.Level == LogLevel.Error && e.Message.Contains(value: expected, StringComparison.Ordinal)
        );
    }

    [Theory]
    [InlineData("<RunAnalyzers>false</RunAnalyzers>")]
    [InlineData("<RunAnalyzersDuringBuild>false</RunAnalyzersDuringBuild>")]
    [InlineData("<WarningLevel>4</WarningLevel>")]
    [InlineData("<AnalysisMode>Default</AnalysisMode>")]
    [InlineData("<AnalysisLevel>8.0-none</AnalysisLevel>")]
    public async Task WhenImportedFileDisablesAnalyzersErrorNamesTheFileAsync(string property)
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(relativePath: "Directory.Build.targets", content: Props(property));

        IReadOnlyList<CapturedLogEntry> entries = await this.RunAnalyzersAsync(repo: repo, csproj: EmptyProject);

        Assert.Contains(
            entries,
            e => e.Level == LogLevel.Error && e.Message.Contains(value: file, StringComparison.Ordinal)
        );
    }

    [Theory]
    [InlineData(
        "<ItemGroup><GlobalAnalyzerConfigFiles Include=\"weak.globalconfig\" /></ItemGroup>",
        "GlobalAnalyzerConfigFiles"
    )]
    [InlineData("<ItemGroup><EditorConfigFiles Include=\"weak.editorconfig\" /></ItemGroup>", "EditorConfigFiles")]
    [InlineData("<ItemGroup><Analyzer Remove=\"@(Analyzer)\" /></ItemGroup>", "Analyzer item")]
    [InlineData("<Target Name=\"X\"><ItemGroup><Analyzer Remove=\"Foo.dll\" /></ItemGroup></Target>", "Analyzer item")]
    public async Task WhenAnalyzerItemsAreAddedOrRemovedErrorIsLoggedAsync(string body, string expected)
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(
            relativePath: "Directory.Build.targets",
            content: "<Project>" + body + "</Project>"
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunAnalyzersAsync(
            repo: repo,
            csproj: "<Project Sdk=\"Microsoft.NET.Sdk\">" + body + "</Project>"
        );

        Assert.Contains(
            entries,
            e =>
                e.Level == LogLevel.Error
                && e.Message.Contains(value: file, StringComparison.Ordinal)
                && e.Message.Contains(value: expected, StringComparison.Ordinal)
        );
        Assert.Contains(
            entries,
            e =>
                e.Level == LogLevel.Error
                && e.Message.Contains(value: "Test.csproj", StringComparison.Ordinal)
                && e.Message.Contains(value: expected, StringComparison.Ordinal)
        );
    }

    // ──────────────────────────────────────────────────────────────
    // Property checks against imported files
    // ──────────────────────────────────────────────────────────────

    private async ValueTask<IReadOnlyList<CapturedLogEntry>> RunPropertyAsync(
        TempRepository repo,
        string propertyName,
        string? requiredValue
    )
    {
        CapturingLogger logger = new();
        ImportedFilePropertyProjectCheck check = new(
            propertyName: propertyName,
            requiredValue: requiredValue,
            canCheck: null,
            projectXmlLoader: TempRepository.Loader(),
            logger: logger
        );

        await check.CheckAsync(project: repo.Project(EmptyProject), cancellationToken: this.CancellationToken());

        return logger.Entries;
    }

    [Theory]
    [InlineData("TreatWarningsAsErrors", "true", "false")]
    [InlineData("CodeAnalysisTreatWarningsAsErrors", "true", "false")]
    [InlineData("AnalysisLevel", "latest", "5.0")]
    [InlineData("AnalysisMode", "AllEnabledByDefault", "Default")]
    [InlineData("EnableNETAnalyzers", "true", "false")]
    [InlineData("EnforceCodeStyleInBuild", "true", "false")]
    public async Task WhenImportedFileOverridesPropertyErrorNamesTheFileAsync(
        string propertyName,
        string required,
        string actual
    )
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(
            relativePath: "Directory.Build.targets",
            content: Props("<" + propertyName + ">" + actual + "</" + propertyName + ">")
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunPropertyAsync(
            repo: repo,
            propertyName: propertyName,
            requiredValue: required
        );

        Assert.Contains(
            entries,
            e =>
                e.Level == LogLevel.Error
                && e.Message.Contains(value: file, StringComparison.Ordinal)
                && e.Message.Contains(value: propertyName, StringComparison.Ordinal)
        );
    }

    [Fact]
    public async Task WhenImportedFileUsesRequiredValueNoErrorIsLoggedAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(
            relativePath: "Directory.Build.props",
            content: Props("<TreatWarningsAsErrors>True</TreatWarningsAsErrors>")
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunPropertyAsync(
            repo: repo,
            propertyName: "TreatWarningsAsErrors",
            requiredValue: "true"
        );

        Assert.DoesNotContain(collection: entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenImportedFileDefinesProhibitedPropertyErrorNamesTheFileAsync()
    {
        using TempRepository repo = new();
        string file = await repo.WriteAsync(
            relativePath: "Directory.Build.props",
            content: Props("<CodeAnalysisRuleSet>x.ruleset</CodeAnalysisRuleSet>")
        );

        IReadOnlyList<CapturedLogEntry> entries = await this.RunPropertyAsync(
            repo: repo,
            propertyName: "CodeAnalysisRuleSet",
            requiredValue: null
        );

        Assert.Contains(
            entries,
            e => e.Level == LogLevel.Error && e.Message.Contains(value: file, StringComparison.Ordinal)
        );
    }

    [Fact]
    public async Task WhenPropertyCheckCannotCheckProjectImportedFilesAreIgnoredAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(
            relativePath: "Directory.Build.props",
            content: Props("<TreatWarningsAsErrors>false</TreatWarningsAsErrors>")
        );
        CapturingLogger logger = new();
        ImportedFilePropertyProjectCheck check = new(
            propertyName: "TreatWarningsAsErrors",
            requiredValue: "true",
            canCheck: static _ => false,
            projectXmlLoader: TempRepository.Loader(),
            logger: logger
        );

        await check.CheckAsync(project: repo.Project(EmptyProject), cancellationToken: this.CancellationToken());

        Assert.Empty(logger.Entries);
    }
}
