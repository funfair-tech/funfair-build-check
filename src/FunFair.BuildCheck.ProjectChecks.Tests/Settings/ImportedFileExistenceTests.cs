using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Settings;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.Settings;

public sealed class ImportedFileExistenceTests : TestBase
{
    private const string PROJECT_NAME = "Sample.Project";
    private const string COMMON_PROPS_IMPORT = "$(SolutionDir)common.props";
    private const string UNIT_TESTS_PROPS_IMPORT = "$(SolutionDir)UnitTests.props";
    private const int MISSING_IMPORT_EVENT_ID = 1;
    private const int MISSING_FILE_EVENT_ID = 2;

    // ──────────────────────────────────────────────────────────────
    // ImportCommonProps
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task ImportCommonPropsWithImportedFilePresentLogsNoErrorAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: "common.props", content: "<Project />");

        CapturingLogger<ImportCommonProps> logger = await this.RunImportCommonPropsAsync(
            repo: repo,
            projectImport: COMMON_PROPS_IMPORT,
            solutionDirectory: repo.Root,
            importElement: PlainImport(COMMON_PROPS_IMPORT)
        );

        Assert.Empty(logger.Entries);
    }

    [Fact]
    public async Task ImportCommonPropsWithConditionalImportAndFilePresentLogsNoErrorAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: "common.props", content: "<Project />");

        CapturingLogger<ImportCommonProps> logger = await this.RunImportCommonPropsAsync(
            repo: repo,
            projectImport: COMMON_PROPS_IMPORT,
            solutionDirectory: repo.Root,
            importElement: ConditionalImport(COMMON_PROPS_IMPORT)
        );

        Assert.Empty(logger.Entries);
    }

    [Fact]
    public async Task ImportCommonPropsWithImportedFileMissingLogsErrorNamingProjectAndFileAsync()
    {
        using TempRepository repo = new();

        CapturingLogger<ImportCommonProps> logger = await this.RunImportCommonPropsAsync(
            repo: repo,
            projectImport: COMMON_PROPS_IMPORT,
            solutionDirectory: repo.Root,
            importElement: PlainImport(COMMON_PROPS_IMPORT)
        );

        AssertSingleMissingFileError(
            entries: logger.Entries,
            eventId: MISSING_FILE_EVENT_ID,
            expectedFile: Path.Combine(path1: repo.Root, path2: "common.props")
        );
    }

    [Fact]
    public async Task ImportCommonPropsWithConditionalImportAndFileMissingLogsErrorAsync()
    {
        using TempRepository repo = new();

        CapturingLogger<ImportCommonProps> logger = await this.RunImportCommonPropsAsync(
            repo: repo,
            projectImport: COMMON_PROPS_IMPORT,
            solutionDirectory: repo.Root,
            importElement: ConditionalImport(COMMON_PROPS_IMPORT)
        );

        AssertSingleMissingFileError(
            entries: logger.Entries,
            eventId: MISSING_FILE_EVENT_ID,
            expectedFile: Path.Combine(path1: repo.Root, path2: "common.props")
        );
    }

    [Fact]
    public async Task ImportCommonPropsWithImportMissingLogsOnlyTheMissingImportErrorAsync()
    {
        using TempRepository repo = new();

        CapturingLogger<ImportCommonProps> logger = await this.RunImportCommonPropsAsync(
            repo: repo,
            projectImport: COMMON_PROPS_IMPORT,
            solutionDirectory: repo.Root,
            importElement: string.Empty
        );

        CapturedLogEntry entry = Assert.Single(logger.Entries);
        Assert.Equal(expected: MISSING_IMPORT_EVENT_ID, actual: entry.EventId.Id);
    }

    [Fact]
    public async Task ImportCommonPropsWithoutSolutionDirectoryDoesNotCheckTheFileAsync()
    {
        using TempRepository repo = new();

        CapturingLogger<ImportCommonProps> logger = await this.RunImportCommonPropsAsync(
            repo: repo,
            projectImport: COMMON_PROPS_IMPORT,
            solutionDirectory: string.Empty,
            importElement: PlainImport(COMMON_PROPS_IMPORT)
        );

        Assert.Empty(logger.Entries);
    }

    [Fact]
    public async Task ImportCommonPropsUsingAnotherPropertyDoesNotCheckTheFileAsync()
    {
        const string projectImport = "$(SolutionDir)$(Configuration).props";
        using TempRepository repo = new();

        CapturingLogger<ImportCommonProps> logger = await this.RunImportCommonPropsAsync(
            repo: repo,
            projectImport: projectImport,
            solutionDirectory: repo.Root,
            importElement: PlainImport(projectImport)
        );

        Assert.Empty(logger.Entries);
    }

    [Fact]
    public async Task ImportCommonPropsWithRelativeImportResolvesAgainstTheProjectFolderAsync()
    {
        const string projectImport = "../../common.props";
        using TempRepository repo = new();

        CapturingLogger<ImportCommonProps> logger = await this.RunImportCommonPropsAsync(
            repo: repo,
            projectImport: projectImport,
            solutionDirectory: repo.Root,
            importElement: PlainImport(projectImport)
        );

        AssertSingleMissingFileError(
            entries: logger.Entries,
            eventId: MISSING_FILE_EVENT_ID,
            expectedFile: Path.Combine(path1: repo.Root, path2: "common.props")
        );
    }

    [Fact]
    public async Task ImportCommonPropsWithRelativeImportAndFilePresentLogsNoErrorAsync()
    {
        const string projectImport = "../../common.props";
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: "common.props", content: "<Project />");

        CapturingLogger<ImportCommonProps> logger = await this.RunImportCommonPropsAsync(
            repo: repo,
            projectImport: projectImport,
            solutionDirectory: repo.Root,
            importElement: PlainImport(projectImport)
        );

        Assert.Empty(logger.Entries);
    }

    // ──────────────────────────────────────────────────────────────
    // TestProjectsMustImportUnitTestsProps
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task UnitTestsPropsWithImportedFilePresentLogsNoErrorAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: "UnitTests.props", content: "<Project />");

        CapturingLogger<TestProjectsMustImportUnitTestsProps> logger = await this.RunUnitTestsPropsAsync(
            repo: repo,
            importElement: PlainImport(UNIT_TESTS_PROPS_IMPORT)
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task UnitTestsPropsWithConditionalImportAndFilePresentLogsNoErrorAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: "UnitTests.props", content: "<Project />");

        CapturingLogger<TestProjectsMustImportUnitTestsProps> logger = await this.RunUnitTestsPropsAsync(
            repo: repo,
            importElement: ConditionalImport(UNIT_TESTS_PROPS_IMPORT)
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task UnitTestsPropsWithImportedFileMissingLogsErrorNamingProjectAndFileAsync()
    {
        using TempRepository repo = new();

        CapturingLogger<TestProjectsMustImportUnitTestsProps> logger = await this.RunUnitTestsPropsAsync(
            repo: repo,
            importElement: PlainImport(UNIT_TESTS_PROPS_IMPORT)
        );

        AssertSingleMissingFileError(
            entries: logger.Entries,
            eventId: MISSING_FILE_EVENT_ID,
            expectedFile: Path.Combine(path1: repo.Root, path2: "UnitTests.props")
        );
    }

    [Fact]
    public async Task UnitTestsPropsWithConditionalImportAndFileMissingLogsErrorAsync()
    {
        using TempRepository repo = new();

        CapturingLogger<TestProjectsMustImportUnitTestsProps> logger = await this.RunUnitTestsPropsAsync(
            repo: repo,
            importElement: ConditionalImport(UNIT_TESTS_PROPS_IMPORT)
        );

        AssertSingleMissingFileError(
            entries: logger.Entries,
            eventId: MISSING_FILE_EVENT_ID,
            expectedFile: Path.Combine(path1: repo.Root, path2: "UnitTests.props")
        );
    }

    [Fact]
    public async Task UnitTestsPropsWithImportMissingLogsOnlyTheMissingImportErrorAsync()
    {
        using TempRepository repo = new();

        CapturingLogger<TestProjectsMustImportUnitTestsProps> logger = await this.RunUnitTestsPropsAsync(
            repo: repo,
            importElement: string.Empty
        );

        CapturedLogEntry entry = Assert.Single(collection: logger.Entries, predicate: e => e.Level == LogLevel.Error);
        Assert.Equal(expected: MISSING_IMPORT_EVENT_ID, actual: entry.EventId.Id);
    }

    // ──────────────────────────────────────────────────────────────
    // ImportedPropsFilesMustExist
    // ──────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("Analyzer.props")]
    [InlineData("NativeAot.props")]
    [InlineData("SourceGenerator.props")]
    public async Task DetectionImportWithFilePresentLogsNoErrorAsync(string fileName)
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: fileName, content: "<Project />");

        CapturingLogger<ImportedPropsFilesMustExist> logger = await this.RunDetectionImportsAsync(
            repo: repo,
            importElement: PlainImport("$(SolutionDir)" + fileName)
        );

        Assert.Empty(logger.Entries);
    }

    [Theory]
    [InlineData("Analyzer.props")]
    [InlineData("NativeAot.props")]
    [InlineData("SourceGenerator.props")]
    public async Task DetectionImportWithConditionalImportAndFilePresentLogsNoErrorAsync(string fileName)
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: fileName, content: "<Project />");

        CapturingLogger<ImportedPropsFilesMustExist> logger = await this.RunDetectionImportsAsync(
            repo: repo,
            importElement: ConditionalImport("$(SolutionDir)" + fileName)
        );

        Assert.Empty(logger.Entries);
    }

    [Theory]
    [InlineData("Analyzer.props")]
    [InlineData("NativeAot.props")]
    [InlineData("SourceGenerator.props")]
    public async Task DetectionImportWithFileMissingLogsErrorNamingProjectAndFileAsync(string fileName)
    {
        using TempRepository repo = new();

        CapturingLogger<ImportedPropsFilesMustExist> logger = await this.RunDetectionImportsAsync(
            repo: repo,
            importElement: PlainImport("$(SolutionDir)" + fileName)
        );

        AssertSingleMissingFileError(
            entries: logger.Entries,
            eventId: 1,
            expectedFile: Path.Combine(path1: repo.Root, path2: fileName)
        );
    }

    [Theory]
    [InlineData("Analyzer.props")]
    [InlineData("NativeAot.props")]
    [InlineData("SourceGenerator.props")]
    public async Task DetectionImportWithConditionalImportAndFileMissingLogsErrorAsync(string fileName)
    {
        using TempRepository repo = new();

        CapturingLogger<ImportedPropsFilesMustExist> logger = await this.RunDetectionImportsAsync(
            repo: repo,
            importElement: ConditionalImport("$(SolutionDir)" + fileName)
        );

        AssertSingleMissingFileError(
            entries: logger.Entries,
            eventId: 1,
            expectedFile: Path.Combine(path1: repo.Root, path2: fileName)
        );
    }

    [Fact]
    public async Task DetectionImportsNotImportedLogNoErrorEvenWhenFilesAreMissingAsync()
    {
        using TempRepository repo = new();

        CapturingLogger<ImportedPropsFilesMustExist> logger = await this.RunDetectionImportsAsync(
            repo: repo,
            importElement: string.Empty
        );

        Assert.Empty(logger.Entries);
    }

    private async Task<CapturingLogger<ImportCommonProps>> RunImportCommonPropsAsync(
        TempRepository repo,
        string projectImport,
        string solutionDirectory,
        string importElement
    )
    {
        IRepositorySettings repositorySettings = GetSubstitute<IRepositorySettings>();
        repositorySettings.ProjectImport.Returns(projectImport);
        repositorySettings.SolutionDirectory.Returns(solutionDirectory);

        CapturingLogger<ImportCommonProps> logger = new();
        ImportCommonProps check = new(repositorySettings: repositorySettings, logger: logger);

        await check.CheckAsync(
            project: BuildProject(repo: repo, propertyGroup: string.Empty, importElement: importElement),
            cancellationToken: this.CancellationToken()
        );

        return logger;
    }

    private async Task<CapturingLogger<TestProjectsMustImportUnitTestsProps>> RunUnitTestsPropsAsync(
        TempRepository repo,
        string importElement
    )
    {
        CapturingLogger<TestProjectsMustImportUnitTestsProps> logger = new();
        TestProjectsMustImportUnitTestsProps check = new(
            repositorySettings: SolutionSettings(repo.Root),
            logger: logger
        );

        await check.CheckAsync(
            project: BuildProject(
                repo: repo,
                propertyGroup: "<PropertyGroup><IsTestProject>true</IsTestProject></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup>",
                importElement: importElement
            ),
            cancellationToken: this.CancellationToken()
        );

        return logger;
    }

    private async Task<CapturingLogger<ImportedPropsFilesMustExist>> RunDetectionImportsAsync(
        TempRepository repo,
        string importElement
    )
    {
        CapturingLogger<ImportedPropsFilesMustExist> logger = new();
        ImportedPropsFilesMustExist check = new(repositorySettings: SolutionSettings(repo.Root), logger: logger);

        await check.CheckAsync(
            project: BuildProject(repo: repo, propertyGroup: string.Empty, importElement: importElement),
            cancellationToken: this.CancellationToken()
        );

        return logger;
    }

    private static IRepositorySettings SolutionSettings(string solutionDirectory)
    {
        IRepositorySettings repositorySettings = GetSubstitute<IRepositorySettings>();
        repositorySettings.SolutionDirectory.Returns(solutionDirectory);

        return repositorySettings;
    }

    private static ProjectContext BuildProject(TempRepository repo, string propertyGroup, string importElement)
    {
        return repo.Project($"<Project Sdk=\"Microsoft.NET.Sdk\">{propertyGroup}{importElement}</Project>") with
        {
            Name = PROJECT_NAME,
        };
    }

    private static string PlainImport(string projectImport)
    {
        return $"<Import Project=\"{projectImport}\" />";
    }

    private static string ConditionalImport(string projectImport)
    {
        return $"<Import Project=\"{projectImport}\" Condition=\"Exists('{projectImport}')\" />";
    }

    private static void AssertSingleMissingFileError(
        IReadOnlyList<CapturedLogEntry> entries,
        int eventId,
        string expectedFile
    )
    {
        CapturedLogEntry entry = Assert.Single(collection: entries, predicate: e => e.Level == LogLevel.Error);
        Assert.Equal(expected: eventId, actual: entry.EventId.Id);
        Assert.Contains(
            expectedSubstring: PROJECT_NAME,
            actualString: entry.Message,
            comparisonType: StringComparison.Ordinal
        );
        Assert.Contains(
            expectedSubstring: expectedFile,
            actualString: entry.Message,
            comparisonType: StringComparison.Ordinal
        );
    }
}
