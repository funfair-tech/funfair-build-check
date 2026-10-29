using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Settings;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.Settings;

public sealed class SymbolPackageFormatPolicyTests : TestBase
{
    [Fact]
    public async Task WhenPackableLibraryUsesSnupkgNoErrorIsLoggedAsync()
    {
        CapturingLogger<SymbolPackageFormatPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><SymbolPackageFormat>snupkg</SymbolPackageFormat></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenPackableLibraryIsMissingSymbolPackageFormatErrorIsLoggedAsync()
    {
        CapturingLogger<SymbolPackageFormatPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>"
        );

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenPackableLibraryUsesWrongSymbolPackageFormatErrorIsLoggedAsync()
    {
        CapturingLogger<SymbolPackageFormatPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><SymbolPackageFormat>symbols.nupkg</SymbolPackageFormat></PropertyGroup></Project>"
        );

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenProjectIsNotPackableCheckIsSkippedAsync()
    {
        CapturingLogger<SymbolPackageFormatPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenProjectIsAnalyzerCheckIsSkippedAsync()
    {
        CapturingLogger<SymbolPackageFormatPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><Import Project=\"$(SolutionDir)Analyzer.props\" /><PropertyGroup></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenProjectIsDotNetToolCheckIsSkippedAsync()
    {
        CapturingLogger<SymbolPackageFormatPolicy> logger = await this.RunCheckAsync(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><PackAsTool>True</PackAsTool></PropertyGroup></Project>"
        );

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    private async Task<CapturingLogger<SymbolPackageFormatPolicy>> RunCheckAsync(string csProjXml)
    {
        XmlDocument doc = new();
        doc.LoadXml(csProjXml);
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<SymbolPackageFormatPolicy> logger = new();
        SymbolPackageFormatPolicy check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        return logger;
    }
}
