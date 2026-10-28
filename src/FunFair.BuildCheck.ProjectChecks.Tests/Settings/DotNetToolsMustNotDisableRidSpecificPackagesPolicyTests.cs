using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Settings;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.Settings;

public sealed class DotNetToolsMustNotDisableRidSpecificPackagesPolicyTests : TestBase
{
    [Fact]
    public Task WhenNotAToolProjectAndCreateRidSpecificToolPackagesFalseWithRuntimeIdentifiersNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            name: "Library.csproj",
            csproj: """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <CreateRidSpecificToolPackages>false</CreateRidSpecificToolPackages>
                <RuntimeIdentifiers>linux-x64;win-x64</RuntimeIdentifiers>
              </PropertyGroup>
            </Project>
            """
        );

        return this.RunCheckAsync(project, expectError: false).AsTask();
    }

    [Fact]
    public Task WhenToolProjectWithCreateRidSpecificToolPackagesFalseAndRuntimeIdentifiersErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            name: "MyTool.csproj",
            csproj: """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <PackAsTool>true</PackAsTool>
                <CreateRidSpecificToolPackages>false</CreateRidSpecificToolPackages>
                <RuntimeIdentifiers>linux-x64;win-x64</RuntimeIdentifiers>
              </PropertyGroup>
            </Project>
            """
        );

        return this.RunCheckAsync(project, expectError: true).AsTask();
    }

    [Fact]
    public Task WhenToolProjectWithCreateRidSpecificToolPackagesFalseCaseInsensitiveAndRuntimeIdentifiersErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            name: "MyTool.csproj",
            csproj: """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <PackAsTool>true</PackAsTool>
                <CreateRidSpecificToolPackages>False</CreateRidSpecificToolPackages>
                <RuntimeIdentifiers>linux-x64</RuntimeIdentifiers>
              </PropertyGroup>
            </Project>
            """
        );

        return this.RunCheckAsync(project, expectError: true).AsTask();
    }

    [Fact]
    public Task WhenToolProjectWithCreateRidSpecificToolPackagesFalseAndSingularRuntimeIdentifierNoErrorIsLoggedAsync()
    {
        // Singular RuntimeIdentifier does not feed the SDK's CreateRidSpecificToolPackages default
        // (see Microsoft.NET.PackTool.targets: only ToolPackageRuntimeIdentifiers/RuntimeIdentifiers do),
        // so it must not be treated as a trigger for this check.
        ProjectContext project = BuildProjectContext(
            name: "MyTool.csproj",
            csproj: """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <PackAsTool>true</PackAsTool>
                <CreateRidSpecificToolPackages>false</CreateRidSpecificToolPackages>
                <RuntimeIdentifier>linux-x64</RuntimeIdentifier>
              </PropertyGroup>
            </Project>
            """
        );

        return this.RunCheckAsync(project, expectError: false).AsTask();
    }

    [Fact]
    public Task WhenToolProjectWithCreateRidSpecificToolPackagesFalseAndToolPackageRuntimeIdentifiersErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            name: "MyTool.csproj",
            csproj: """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <PackAsTool>true</PackAsTool>
                <CreateRidSpecificToolPackages>false</CreateRidSpecificToolPackages>
                <ToolPackageRuntimeIdentifiers>linux-x64;win-x64</ToolPackageRuntimeIdentifiers>
              </PropertyGroup>
            </Project>
            """
        );

        return this.RunCheckAsync(project, expectError: true).AsTask();
    }

    [Fact]
    public Task WhenToolProjectIdentifiedByIsToolWithCreateRidSpecificToolPackagesFalseAndRuntimeIdentifiersErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            name: "MyTool.csproj",
            csproj: """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <IsTool>true</IsTool>
                <CreateRidSpecificToolPackages>false</CreateRidSpecificToolPackages>
                <RuntimeIdentifiers>linux-x64</RuntimeIdentifiers>
              </PropertyGroup>
            </Project>
            """
        );

        return this.RunCheckAsync(project, expectError: true).AsTask();
    }

    [Fact]
    public Task WhenToolProjectIdentifiedByToolCommandNameWithCreateRidSpecificToolPackagesFalseAndRuntimeIdentifiersErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            name: "MyTool.csproj",
            csproj: """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <ToolCommandName>mytool</ToolCommandName>
                <CreateRidSpecificToolPackages>false</CreateRidSpecificToolPackages>
                <RuntimeIdentifiers>linux-x64</RuntimeIdentifiers>
              </PropertyGroup>
            </Project>
            """
        );

        return this.RunCheckAsync(project, expectError: true).AsTask();
    }

    [Fact]
    public Task WhenToolProjectWithCreateRidSpecificToolPackagesFalseAndNoRuntimeIdentifiersNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            name: "MyTool.csproj",
            csproj: """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <PackAsTool>true</PackAsTool>
                <CreateRidSpecificToolPackages>false</CreateRidSpecificToolPackages>
              </PropertyGroup>
            </Project>
            """
        );

        return this.RunCheckAsync(project, expectError: false).AsTask();
    }

    [Fact]
    public Task WhenToolProjectWithRuntimeIdentifiersAndCreateRidSpecificToolPackagesNotSetNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            name: "MyTool.csproj",
            csproj: """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <PackAsTool>true</PackAsTool>
                <RuntimeIdentifiers>linux-x64;win-x64</RuntimeIdentifiers>
              </PropertyGroup>
            </Project>
            """
        );

        return this.RunCheckAsync(project, expectError: false).AsTask();
    }

    [Fact]
    public Task WhenToolProjectWithCreateRidSpecificToolPackagesTrueAndRuntimeIdentifiersNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            name: "MyTool.csproj",
            csproj: """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <PackAsTool>true</PackAsTool>
                <CreateRidSpecificToolPackages>true</CreateRidSpecificToolPackages>
                <RuntimeIdentifiers>linux-x64;win-x64</RuntimeIdentifiers>
              </PropertyGroup>
            </Project>
            """
        );

        return this.RunCheckAsync(project, expectError: false).AsTask();
    }

    private async ValueTask RunCheckAsync(ProjectContext project, bool expectError)
    {
        CapturingLogger<DotNetToolsMustNotDisableRidSpecificPackagesPolicy> logger = new();
        DotNetToolsMustNotDisableRidSpecificPackagesPolicy check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        if (expectError)
        {
            Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
        }
        else
        {
            Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
        }
    }

    private static ProjectContext BuildProjectContext(string name, string csproj)
    {
        XmlDocument doc = new();
        doc.LoadXml(csproj);

        return new(Name: name, Folder: "/test", CsProjXml: doc);
    }
}
