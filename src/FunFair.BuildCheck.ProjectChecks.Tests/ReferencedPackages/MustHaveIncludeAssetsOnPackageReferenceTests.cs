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
    [Theory]
    // Correct default value.
    [InlineData("SomePackage", "IncludeAssets=\"compile;runtime\"")]
    // Comparison is order-independent: "runtime;compile" is equivalent to "compile;runtime".
    [InlineData("SomePackage", "IncludeAssets=\"runtime;compile\"")]
    // PrivateAssets="All" + ExcludeAssets="runtime" together mark this as an analyzer-style
    // reference, exempt from the IncludeAssets policy even with no IncludeAssets present.
    [InlineData("SomeAnalyzer", "PrivateAssets=\"All\" ExcludeAssets=\"runtime\"")]
    // Per-package override: this package requires "all" rather than the default value.
    [InlineData("xunit.v3.aot.mtp-v2", "IncludeAssets=\"all\"")]
    [InlineData("LibGit2Sharp", "IncludeAssets=\"all\"")]
    public async Task WhenPackageReferenceMatchesPolicyNoErrorIsLoggedAsync(string packageId, string attributes)
    {
        XmlDocument doc = new();
        doc.LoadXml(
            $"<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup><PackageReference Include=\"{packageId}\" Version=\"1.0.0\" {attributes} /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<MustHaveIncludeAssetsOnPackageReference> logger = new();
        MustHaveIncludeAssetsOnPackageReference check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Theory]
    // Missing IncludeAssets entirely.
    [InlineData("SomePackage", "")]
    // Whitespace-only IncludeAssets is treated the same as missing.
    [InlineData("SomePackage", "IncludeAssets=\"  \"")]
    // Wrong default value.
    [InlineData("SomePackage", "IncludeAssets=\"all\"")]
    // Only one of the two exemption attributes is present, so the package is still checked.
    [InlineData("SomePackage", "PrivateAssets=\"All\"")]
    [InlineData("SomePackage", "ExcludeAssets=\"runtime\"")]
    // "compile;runtime" is the wrong value for packages with an "all" override.
    [InlineData("xunit.v3.aot.mtp-v2", "IncludeAssets=\"compile;runtime\"")]
    [InlineData("LibGit2Sharp", "IncludeAssets=\"compile;runtime\"")]
    public async Task WhenPackageReferenceViolatesPolicyErrorIsLoggedAsync(string packageId, string attributes)
    {
        XmlDocument doc = new();
        doc.LoadXml(
            $"<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup><PackageReference Include=\"{packageId}\" Version=\"1.0.0\" {attributes} /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<MustHaveIncludeAssetsOnPackageReference> logger = new();
        MustHaveIncludeAssetsOnPackageReference check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }
}
