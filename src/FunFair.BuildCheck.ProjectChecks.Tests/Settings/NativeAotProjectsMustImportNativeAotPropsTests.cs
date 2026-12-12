using System;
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

public sealed class NativeAotProjectsMustImportNativeAotPropsTests : TestBase
{
    private const string PROJECT_NAME = "Sample.Aot.csproj";
    private const string NATIVE_AOT_PROPS = "NativeAot.props";
    private const string NATIVE_AOT_PROPS_IMPORT = "$(SolutionDir)NativeAot.props";
    private const string PLAIN_IMPORT = "<Import Project=\"$(SolutionDir)NativeAot.props\" />";
    private const string CONDITIONAL_IMPORT =
        "<Import Project=\"$(SolutionDir)NativeAot.props\" Condition=\"Exists('$(SolutionDir)NativeAot.props')\" />";
    private const int MISSING_IMPORT_EVENT_ID = 1;
    private const int MISSING_FILE_EVENT_ID = 2;

    [Theory]
    [InlineData("true")]
    [InlineData("True")]
    public async Task PublishAotProjectWithoutImportLogsErrorAsync(string publishAot)
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: NATIVE_AOT_PROPS, content: "<Project />");

        CapturingLogger<NativeAotProjectsMustImportNativeAotProps> logger = await this.RunAsync(
            repo: repo,
            publishAot: publishAot,
            importElement: string.Empty
        );

        CapturedLogEntry entry = Assert.Single(collection: logger.Entries, predicate: e => e.Level == LogLevel.Error);
        Assert.Equal(expected: MISSING_IMPORT_EVENT_ID, actual: entry.EventId.Id);
        Assert.Contains(
            expectedSubstring: PROJECT_NAME,
            actualString: entry.Message,
            comparisonType: StringComparison.Ordinal
        );
        Assert.Contains(
            expectedSubstring: NATIVE_AOT_PROPS_IMPORT,
            actualString: entry.Message,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Fact]
    public async Task PublishAotProjectWithConditionalImportAndFilePresentLogsNoErrorAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: NATIVE_AOT_PROPS, content: "<Project />");

        CapturingLogger<NativeAotProjectsMustImportNativeAotProps> logger = await this.RunAsync(
            repo: repo,
            publishAot: "true",
            importElement: CONDITIONAL_IMPORT
        );

        Assert.Empty(logger.Entries);
    }

    [Fact]
    public async Task PublishAotProjectWithPlainImportAndFilePresentLogsNoErrorAsync()
    {
        using TempRepository repo = new();
        await repo.WriteAsync(relativePath: NATIVE_AOT_PROPS, content: "<Project />");

        CapturingLogger<NativeAotProjectsMustImportNativeAotProps> logger = await this.RunAsync(
            repo: repo,
            publishAot: "true",
            importElement: PLAIN_IMPORT
        );

        Assert.Empty(logger.Entries);
    }

    [Fact]
    public async Task PublishAotProjectWithImportAndFileMissingLogsErrorNamingTheFileAsync()
    {
        using TempRepository repo = new();

        CapturingLogger<NativeAotProjectsMustImportNativeAotProps> logger = await this.RunAsync(
            repo: repo,
            publishAot: "true",
            importElement: CONDITIONAL_IMPORT
        );

        CapturedLogEntry entry = Assert.Single(collection: logger.Entries, predicate: e => e.Level == LogLevel.Error);
        Assert.Equal(expected: MISSING_FILE_EVENT_ID, actual: entry.EventId.Id);
        Assert.Contains(
            expectedSubstring: PROJECT_NAME,
            actualString: entry.Message,
            comparisonType: StringComparison.Ordinal
        );
        Assert.Contains(
            expectedSubstring: Path.Combine(path1: repo.Root, path2: NATIVE_AOT_PROPS),
            actualString: entry.Message,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Theory]
    [InlineData("false")]
    [InlineData("")]
    public async Task ProjectWithoutPublishAotEnabledAndWithoutImportLogsNoErrorAsync(string publishAot)
    {
        using TempRepository repo = new();

        CapturingLogger<NativeAotProjectsMustImportNativeAotProps> logger = await this.RunAsync(
            repo: repo,
            publishAot: publishAot,
            importElement: string.Empty
        );

        Assert.Empty(logger.Entries);
    }

    [Fact]
    public async Task ProjectWithoutPublishAotPropertyAndWithoutImportLogsNoErrorAsync()
    {
        using TempRepository repo = new();

        CapturingLogger<NativeAotProjectsMustImportNativeAotProps> logger = await this.RunCheckAsync(
            repo: repo,
            csproj: "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup></Project>"
        );

        Assert.Empty(logger.Entries);
    }

    private Task<CapturingLogger<NativeAotProjectsMustImportNativeAotProps>> RunAsync(
        TempRepository repo,
        string publishAot,
        string importElement
    )
    {
        return this.RunCheckAsync(
            repo: repo,
            csproj: $"<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><PublishAot>{publishAot}</PublishAot></PropertyGroup>{importElement}</Project>"
        );
    }

    private async Task<CapturingLogger<NativeAotProjectsMustImportNativeAotProps>> RunCheckAsync(
        TempRepository repo,
        string csproj
    )
    {
        IRepositorySettings repositorySettings = GetSubstitute<IRepositorySettings>();
        repositorySettings.SolutionDirectory.Returns(repo.Root);

        CapturingLogger<NativeAotProjectsMustImportNativeAotProps> logger = new();
        NativeAotProjectsMustImportNativeAotProps check = new(repositorySettings: repositorySettings, logger: logger);

        await check.CheckAsync(
            project: repo.Project(csproj) with
            {
                Name = PROJECT_NAME,
            },
            cancellationToken: this.CancellationToken()
        );

        return logger;
    }
}
