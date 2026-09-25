using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Settings;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.Settings;

public sealed class FeaturesPolicyTests : TestBase
{
    private const int FEATURES_NOT_SPECIFIED = 1;
    private const int CONFIGURATION_DOES_NOT_SPECIFY_FEATURES = 2;
    private const int MISSING_REQUIRED_FEATURE = 3;
    private const int UNKNOWN_FEATURE = 4;
    private const int DUPLICATE_FEATURE = 5;
    private const int INVALID_RUNTIME_ASYNC_VALUE = 6;
    private const int RUNTIME_ASYNC_REQUIRES_NET11 = 7;

    [Theory]
    [InlineData("strict;flow-analysis", "net10.0")]
    [InlineData("flow-analysis;strict", "net10.0")]
    [InlineData(" strict ; flow-analysis ;", "net10.0")]
    [InlineData("STRICT;Flow-Analysis", "net10.0")]
    [InlineData("strict;flow-analysis", null)]
    [InlineData("strict;flow-analysis;runtime-async=on", "net11.0")]
    [InlineData("strict;flow-analysis;runtime-async=off", "net11.0")]
    [InlineData("runtime-async=on;strict;flow-analysis", "net11.0")]
    [InlineData("strict;runtime-async=off;flow-analysis", "net12.0")]
    [InlineData("strict;flow-analysis;runtime-async=on", "net11.0-windows")]
    [InlineData("strict;flow-analysis;runtime-async=on", "net11.0;net12.0")]
    [InlineData("STRICT;Flow-Analysis;Runtime-Async=ON", "net11.0")]
    [InlineData("strict;flow-analysis;runtime-async = on", "net11.0")]
    public async Task WhenFeaturesAreValidNoErrorIsLoggedAsync(string features, string? targetFrameworks)
    {
        CapturingLogger<FeaturesPolicy> logger = await this.CheckAsync(
            project: CreateProject(features: features, targetFrameworks: targetFrameworks, folder: "/test")
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Theory]
    [InlineData("strict", "net10.0", MISSING_REQUIRED_FEATURE)]
    [InlineData("flow-analysis", "net10.0", MISSING_REQUIRED_FEATURE)]
    [InlineData("strict;flow-analysis;unknown", "net10.0", UNKNOWN_FEATURE)]
    [InlineData("strict;strict;flow-analysis", "net10.0", DUPLICATE_FEATURE)]
    [InlineData("strict;flow-analysis;flow-analysis", "net10.0", DUPLICATE_FEATURE)]
    [InlineData("STRICT;strict;flow-analysis", "net10.0", DUPLICATE_FEATURE)]
    [InlineData("strict;flow-analysis;runtime-async=on;runtime-async=on", "net11.0", DUPLICATE_FEATURE)]
    [InlineData("strict;flow-analysis;runtime-async=on;runtime-async=off", "net11.0", DUPLICATE_FEATURE)]
    [InlineData("strict;flow-analysis;runtime-async=maybe", "net11.0", INVALID_RUNTIME_ASYNC_VALUE)]
    [InlineData("strict;flow-analysis;runtime-async=", "net11.0", INVALID_RUNTIME_ASYNC_VALUE)]
    [InlineData("strict;flow-analysis;runtime-async", "net11.0", INVALID_RUNTIME_ASYNC_VALUE)]
    [InlineData("strict;flow-analysis;runtime-async=on", "net10.0", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("strict;flow-analysis;runtime-async=off", "net10.0", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("runtime-async=on;strict;flow-analysis", "net10.0", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("strict;flow-analysis;runtime-async=on", "net9.0", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("strict;flow-analysis;runtime-async=on", "net8.0", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("strict;flow-analysis;runtime-async=on", "net48", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("strict;flow-analysis;runtime-async=on", "netstandard2.0", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("strict;flow-analysis;runtime-async=on", "netcoreapp3.1", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("strict;flow-analysis;runtime-async=on", "net11.0;net10.0", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("strict;flow-analysis;runtime-async=on", "net10.0;net11.0", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("strict;flow-analysis;runtime-async=on", "$(TargetFrameworkVersion)", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("strict;flow-analysis;runtime-async=on", null, RUNTIME_ASYNC_REQUIRES_NET11)]
    public async Task WhenFeaturesAreInvalidSingleErrorIsLoggedAsync(
        string features,
        string? targetFrameworks,
        int expectedEventId
    )
    {
        CapturingLogger<FeaturesPolicy> logger = await this.CheckAsync(
            project: CreateProject(features: features, targetFrameworks: targetFrameworks, folder: "/test")
        );

        CapturedLogEntry entry = Assert.Single(logger.Entries);

        Assert.Equal(expected: LogLevel.Error, actual: entry.Level);
        Assert.Equal(expected: expectedEventId, actual: entry.EventId.Id);
    }

    [Fact]
    public async Task WhenFeaturesIsEmptyBothRequiredFeaturesAreReportedAsMissingAsync()
    {
        CapturingLogger<FeaturesPolicy> logger = await this.CheckAsync(
            project: CreateProject(features: string.Empty, targetFrameworks: "net10.0", folder: "/test")
        );

        Assert.Equal(expected: 2, actual: logger.Entries.Count);
        Assert.All(
            collection: logger.Entries,
            action: e => Assert.Equal(expected: MISSING_REQUIRED_FEATURE, actual: e.EventId.Id)
        );
    }

    [Fact]
    public async Task WhenFeaturesIsAbsentErrorIsLoggedAsync()
    {
        CapturingLogger<FeaturesPolicy> logger = await this.CheckAsync(
            project: CreateProjectFromXml(
                "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>"
            )
        );

        CapturedLogEntry entry = Assert.Single(logger.Entries);

        Assert.Equal(expected: FEATURES_NOT_SPECIFIED, actual: entry.EventId.Id);
    }

    [Fact]
    public async Task WhenFeaturesIsOnlyMissingFromConfigurationErrorIsLoggedAsync()
    {
        CapturingLogger<FeaturesPolicy> logger = await this.CheckAsync(
            project: CreateProjectFromXml(
                "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup Condition=\"'$(Configuration)'=='Debug'\"><Features>strict;flow-analysis</Features></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)'=='Release'\"></PropertyGroup></Project>"
            )
        );

        CapturedLogEntry entry = Assert.Single(logger.Entries);

        Assert.Equal(expected: CONFIGURATION_DOES_NOT_SPECIFY_FEATURES, actual: entry.EventId.Id);
    }

    [Fact]
    public async Task WhenFeaturesIsGloballySpecifiedConfigurationsDoNotNeedToSpecifyItAsync()
    {
        CapturingLogger<FeaturesPolicy> logger = await this.CheckAsync(
            project: CreateProjectFromXml(
                "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><Features>strict;flow-analysis</Features></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)'=='Release'\"></PropertyGroup></Project>"
            )
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenFeaturesIsSpecifiedInEveryConfigurationNoErrorIsLoggedAsync()
    {
        CapturingLogger<FeaturesPolicy> logger = await this.CheckAsync(
            project: CreateProjectFromXml(
                "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup Condition=\"'$(Configuration)'=='Debug'\"><Features>flow-analysis;strict</Features></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)'=='Release'\"><Features>strict;flow-analysis</Features></PropertyGroup></Project>"
            )
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Theory]
    [InlineData("{\"sdk\":{\"version\":\"11.0.100\"}}", null)]
    [InlineData("{\"sdk\":{\"version\":\"11.0.100-rc.1.26425.128\"}}", null)]
    [InlineData("{\"sdk\":{\"version\":\"12.0.100\"}}", null)]
    [InlineData("{ // comment\n \"sdk\": { \"version\": \"11.0.100\", }, }", null)]
    [InlineData("{\"sdk\":{\"version\":\"10.0.300\"}}", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("{\"sdk\":{\"version\":\"9.0.100\"}}", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("{\"sdk\":{}}", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("{\"sdk\":{\"version\":11}}", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("{\"sdk\":{\"version\":\"latest\"}}", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("{\"sdk\":\"11.0.100\"}", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("[]", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("{ invalid json }", RUNTIME_ASYNC_REQUIRES_NET11)]
    public async Task WhenProjectHasNoTargetFrameworkGlobalJsonSdkVersionIsUsedAsync(
        string globalJson,
        int? expectedEventId
    )
    {
        string tempDir = CreateTempDirectory();

        try
        {
            await File.WriteAllTextAsync(
                path: Path.Combine(path1: tempDir, path2: "global.json"),
                contents: globalJson,
                cancellationToken: this.CancellationToken()
            );

            CapturingLogger<FeaturesPolicy> logger = await this.CheckAsync(
                project: CreateProject(
                    features: "strict;flow-analysis;runtime-async=on",
                    targetFrameworks: null,
                    folder: tempDir
                )
            );

            AssertExpectedEvent(logger: logger, expectedEventId: expectedEventId);
        }
        finally
        {
            Directory.Delete(path: tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task WhenGlobalJsonIsInAParentFolderItIsUsedAsync()
    {
        string tempDir = CreateTempDirectory();

        try
        {
            string projectFolder = Path.Combine(path1: tempDir, path2: "src", path3: "Project");
            Directory.CreateDirectory(projectFolder);

            await File.WriteAllTextAsync(
                path: Path.Combine(path1: tempDir, path2: "global.json"),
                contents: "{\"sdk\":{\"version\":\"11.0.100\"}}",
                cancellationToken: this.CancellationToken()
            );

            CapturingLogger<FeaturesPolicy> logger = await this.CheckAsync(
                project: CreateProject(
                    features: "strict;flow-analysis;runtime-async=on",
                    targetFrameworks: null,
                    folder: projectFolder
                )
            );

            Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
        }
        finally
        {
            Directory.Delete(path: tempDir, recursive: true);
        }
    }

    [Theory]
    [InlineData("net10.0", "11.0.100", RUNTIME_ASYNC_REQUIRES_NET11)]
    [InlineData("net11.0", "10.0.300", null)]
    public async Task WhenProjectHasTargetFrameworkGlobalJsonIsIgnoredAsync(
        string targetFrameworks,
        string sdkVersion,
        int? expectedEventId
    )
    {
        string tempDir = CreateTempDirectory();

        try
        {
            await File.WriteAllTextAsync(
                path: Path.Combine(path1: tempDir, path2: "global.json"),
                contents: $"{{\"sdk\":{{\"version\":\"{sdkVersion}\"}}}}",
                cancellationToken: this.CancellationToken()
            );

            CapturingLogger<FeaturesPolicy> logger = await this.CheckAsync(
                project: CreateProject(
                    features: "strict;flow-analysis;runtime-async=on",
                    targetFrameworks: targetFrameworks,
                    folder: tempDir
                )
            );

            AssertExpectedEvent(logger: logger, expectedEventId: expectedEventId);
        }
        finally
        {
            Directory.Delete(path: tempDir, recursive: true);
        }
    }

    private static void AssertExpectedEvent(CapturingLogger<FeaturesPolicy> logger, int? expectedEventId)
    {
        if (expectedEventId is null)
        {
            Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);

            return;
        }

        CapturedLogEntry entry = Assert.Single(logger.Entries);

        Assert.Equal(expected: expectedEventId.Value, actual: entry.EventId.Id);
    }

    private async Task<CapturingLogger<FeaturesPolicy>> CheckAsync(ProjectContext project)
    {
        CapturingLogger<FeaturesPolicy> logger = new();
        FeaturesPolicy check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        return logger;
    }

    private static ProjectContext CreateProject(string features, string? targetFrameworks, string folder)
    {
        string targetFrameworkElement = targetFrameworks switch
        {
            null => string.Empty,
            _ when targetFrameworks.Contains(value: ';', comparisonType: StringComparison.Ordinal) =>
                $"<TargetFrameworks>{targetFrameworks}</TargetFrameworks>",
            _ => $"<TargetFramework>{targetFrameworks}</TargetFramework>",
        };

        return CreateProjectFromXml(
            xml: $"<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup>{targetFrameworkElement}<Features>{features}</Features></PropertyGroup></Project>",
            folder: folder
        );
    }

    private static ProjectContext CreateProjectFromXml(string xml, string folder = "/test")
    {
        XmlDocument doc = new();
        doc.LoadXml(xml);

        return new(Name: "Test.csproj", Folder: folder, CsProjXml: doc);
    }

    private static string CreateTempDirectory()
    {
        string path = Path.Combine(path1: Path.GetTempPath(), path2: Path.GetRandomFileName());
        Directory.CreateDirectory(path);

        return path;
    }
}
