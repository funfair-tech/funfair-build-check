using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Settings;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.Settings;

public sealed class EnforceExtendedAnalyzerRulesPolicyTests : TestBase
{
    [Fact]
    public async Task WhenProjectIsNotPackableNoErrorIsLoggedAsync()
    {
        CapturingLogger<EnforceExtendedAnalyzerRulesPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenPackableLibrarySetsFalseNoErrorIsLoggedAsync()
    {
        CapturingLogger<EnforceExtendedAnalyzerRulesPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><EnforceExtendedAnalyzerRules>false</EnforceExtendedAnalyzerRules></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenPackableLibraryIsMissingSettingErrorIsLoggedAsync()
    {
        CapturingLogger<EnforceExtendedAnalyzerRulesPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>"
        );

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenPackableLibrarySetsTrueErrorIsLoggedAsync()
    {
        CapturingLogger<EnforceExtendedAnalyzerRulesPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules></PropertyGroup></Project>"
        );

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenAnalyzerSetsTrueNoErrorIsLoggedAsync()
    {
        CapturingLogger<EnforceExtendedAnalyzerRulesPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><Import Project=\"$(SolutionDir)Analyzer.props\" /><PropertyGroup><EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenAnalyzerSetsFalseErrorIsLoggedAsync()
    {
        CapturingLogger<EnforceExtendedAnalyzerRulesPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><Import Project=\"$(SolutionDir)Analyzer.props\" /><PropertyGroup><EnforceExtendedAnalyzerRules>false</EnforceExtendedAnalyzerRules></PropertyGroup></Project>"
        );

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenSourceGeneratorSetsTrueNoErrorIsLoggedAsync()
    {
        CapturingLogger<EnforceExtendedAnalyzerRulesPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><Import Project=\"$(SolutionDir)SourceGenerator.props\" /><PropertyGroup><EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    private async Task<CapturingLogger<EnforceExtendedAnalyzerRulesPolicy>> RunCheckAsync(string csProjXml)
    {
        XmlDocument doc = new();
        doc.LoadXml(csProjXml);
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<EnforceExtendedAnalyzerRulesPolicy> logger = new();
        EnforceExtendedAnalyzerRulesPolicy check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        return logger;
    }
}
