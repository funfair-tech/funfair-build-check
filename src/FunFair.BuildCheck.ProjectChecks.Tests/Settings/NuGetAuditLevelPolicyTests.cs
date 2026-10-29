using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Settings;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.Settings;

public sealed class NuGetAuditLevelPolicyTests : TestBase
{
    private const string XUNIT_REFERENCE =
        "<ItemGroup><PackageReference Include=\"xunit\" Version=\"2.0.0\" /></ItemGroup>";

    [Fact]
    public async Task WhenProductionProjectUsesLowNoErrorIsLoggedAsync()
    {
        CapturingLogger<NuGetAuditLevelPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><NuGetAuditLevel>low</NuGetAuditLevel></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenProductionProjectIsMissingAuditLevelErrorIsLoggedAsync()
    {
        CapturingLogger<NuGetAuditLevelPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>"
        );

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenProductionProjectUsesHighErrorIsLoggedAsync()
    {
        CapturingLogger<NuGetAuditLevelPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><NuGetAuditLevel>high</NuGetAuditLevel></PropertyGroup></Project>"
        );

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenTestProjectUsesHighNoErrorIsLoggedAsync()
    {
        CapturingLogger<NuGetAuditLevelPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><NuGetAuditLevel>high</NuGetAuditLevel></PropertyGroup>"
                + XUNIT_REFERENCE
                + "</Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenTestProjectUsesLowErrorIsLoggedAsync()
    {
        CapturingLogger<NuGetAuditLevelPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><NuGetAuditLevel>low</NuGetAuditLevel></PropertyGroup>"
                + XUNIT_REFERENCE
                + "</Project>"
        );

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenConditionalPropertyGroupIsMissingAuditLevelAndNoGlobalSettingErrorIsLoggedAsync()
    {
        CapturingLogger<NuGetAuditLevelPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><Optimize>true</Optimize></PropertyGroup></Project>"
        );

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenConditionalPropertyGroupHasWrongAuditLevelAndNoGlobalSettingErrorIsLoggedAsync()
    {
        CapturingLogger<NuGetAuditLevelPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><NuGetAuditLevel>high</NuGetAuditLevel></PropertyGroup></Project>"
        );

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenConditionalPropertyGroupHasCorrectAuditLevelNoErrorIsLoggedAsync()
    {
        CapturingLogger<NuGetAuditLevelPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><NuGetAuditLevel>low</NuGetAuditLevel></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenGlobalSettingIsCorrectConditionalPropertyGroupWithoutAuditLevelNoErrorIsLoggedAsync()
    {
        CapturingLogger<NuGetAuditLevelPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><NuGetAuditLevel>low</NuGetAuditLevel></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><Optimize>true</Optimize></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    private async Task<CapturingLogger<NuGetAuditLevelPolicy>> RunCheckAsync(string csProjXml)
    {
        XmlDocument doc = new();
        doc.LoadXml(csProjXml);
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<NuGetAuditLevelPolicy> logger = new();
        NuGetAuditLevelPolicy check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        return logger;
    }
}
