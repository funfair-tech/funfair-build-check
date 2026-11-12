using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Settings;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.Settings;

public sealed class CanCheckOverrideTests : TestBase
{
    // ──────────────────────────────────────────────────────────────
    // XUnitV3ProjectsShouldBeAnExecutable
    // CanCheck: test projects that reference the xunit.v3 package
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldBeAnExecutablePropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterUnitTestTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "OutputType")
        );
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldBeAnExecutablePropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterUnitTestTrivialProjectChecks()
        );

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "OutputType"));
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldBeAnExecutableCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        // Not a test project (no xunit reference) → CanCheck returns false
        XmlDocument doc = new();
        doc.LoadXml("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>");
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterUnitTestTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "OutputType")
        );
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldBeAnExecutableIsTestProjectFalseCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        // IsTestProject=false explicitly → CanCheck returns false even though xunit.v3 is referenced
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsTestProject>false</IsTestProject></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterUnitTestTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "OutputType")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport
    // IsTestProject=false → must not define
    // IsTestProject (via packages) && xunit.v3 → must be true
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupportPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TestingPlatformDotnetTestSupport>true</TestingPlatformDotnetTestSupport></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport> logger = new();
        XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupportPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport> logger = new();
        XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupportNoPackagesNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>");
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport> logger = new();
        XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupportViaExtensibilityCorePropertyIsAbsentErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3.extensibility.core\" Version=\"1.0.0\" /><PackageReference Include=\"NSubstitute\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport> logger = new();
        XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupportIsTestProjectFalseAndPropertyAbsentNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsTestProject>false</IsTestProject></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport> logger = new();
        XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupportIsTestProjectFalseAndPropertyDefinedErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsTestProject>false</IsTestProject><TestingPlatformDotnetTestSupport>true</TestingPlatformDotnetTestSupport></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport> logger = new();
        XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupportIsTestProjectFalseWithIsTestingPlatformApplicationFalseAndPropertyDefinedNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsTestProject>false</IsTestProject><IsTestingPlatformApplication>false</IsTestingPlatformApplication><TestingPlatformDotnetTestSupport>true</TestingPlatformDotnetTestSupport></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport> logger = new();
        XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    // ──────────────────────────────────────────────────────────────
    // XUnitV3ProjectsShouldDefineUseMicrosoftTestingPlatformRunner
    // CanCheck: test projects that reference xunit.v3 or xunit.v3.extensibility.core
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineUseMicrosoftTestingPlatformRunnerPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterUnitTestTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "UseMicrosoftTestingPlatformRunner")
        );
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineUseMicrosoftTestingPlatformRunnerPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterUnitTestTrivialProjectChecks()
        );

        Assert.Contains(
            entries,
            static e => IsPropertyError(entry: e, propertyName: "UseMicrosoftTestingPlatformRunner")
        );
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineUseMicrosoftTestingPlatformRunnerCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        // Not a test project → CanCheck returns false
        XmlDocument doc = new();
        doc.LoadXml("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>");
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterUnitTestTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "UseMicrosoftTestingPlatformRunner")
        );
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineUseMicrosoftTestingPlatformRunnerIsTestProjectFalseCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        // IsTestProject=false explicitly → CanCheck returns false even though xunit.v3 is referenced
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsTestProject>false</IsTestProject></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterUnitTestTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "UseMicrosoftTestingPlatformRunner")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // XUnitV3ProjectsShouldDefineIsTestingPlatformApplication
    // IsTestProject=false → must not define
    // IsTestProject (via packages) && xunit.v3 → must be true
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineIsTestingPlatformApplicationPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsTestingPlatformApplication>true</IsTestingPlatformApplication></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineIsTestingPlatformApplication> logger = new();
        XUnitV3ProjectsShouldDefineIsTestingPlatformApplication check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineIsTestingPlatformApplicationPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineIsTestingPlatformApplication> logger = new();
        XUnitV3ProjectsShouldDefineIsTestingPlatformApplication check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineIsTestingPlatformApplicationNoPackagesNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>");
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineIsTestingPlatformApplication> logger = new();
        XUnitV3ProjectsShouldDefineIsTestingPlatformApplication check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineIsTestingPlatformApplicationViaExtensibilityCorePropertyIsAbsentErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup><ItemGroup><PackageReference Include=\"xunit.v3.extensibility.core\" Version=\"1.0.0\" /><PackageReference Include=\"NSubstitute\" Version=\"1.0.0\" /></ItemGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineIsTestingPlatformApplication> logger = new();
        XUnitV3ProjectsShouldDefineIsTestingPlatformApplication check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineIsTestingPlatformApplicationIsTestProjectFalseAndPropertyAbsentNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsTestProject>false</IsTestProject></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineIsTestingPlatformApplication> logger = new();
        XUnitV3ProjectsShouldDefineIsTestingPlatformApplication check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineIsTestingPlatformApplicationIsTestProjectFalseAndPropertyDefinedErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsTestProject>false</IsTestProject><IsTestingPlatformApplication>true</IsTestingPlatformApplication></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineIsTestingPlatformApplication> logger = new();
        XUnitV3ProjectsShouldDefineIsTestingPlatformApplication check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task WhenXUnitV3ProjectsShouldDefineIsTestingPlatformApplicationIsTestProjectFalseAndPropertyDefinedAsFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsTestProject>false</IsTestProject><IsTestingPlatformApplication>false</IsTestingPlatformApplication></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineIsTestingPlatformApplication> logger = new();
        XUnitV3ProjectsShouldDefineIsTestingPlatformApplication check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    // ──────────────────────────────────────────────────────────────
    // JsonSerializerIsReflectionEnabledByDefaultPolicy
    // CanCheck: packable projects
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenJsonSerializerIsReflectionEnabledByDefaultPolicyPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable><JsonSerializerIsReflectionEnabledByDefault>false</JsonSerializerIsReflectionEnabledByDefault></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "JsonSerializerIsReflectionEnabledByDefault")
        );
    }

    [Fact]
    public async Task WhenJsonSerializerIsReflectionEnabledByDefaultPolicyPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(
            entries,
            static e => IsPropertyError(entry: e, propertyName: "JsonSerializerIsReflectionEnabledByDefault")
        );
    }

    [Fact]
    public async Task WhenJsonSerializerIsReflectionEnabledByDefaultPolicyCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "JsonSerializerIsReflectionEnabledByDefault")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // EnableMicrosoftExtensionsConfigurationBinderSourceGenerator
    // Must not be defined in any project (production registration)
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenEnableMicrosoftExtensionsConfigurationBinderSourceGeneratorIsAbsentNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>");
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e =>
                IsPropertyError(entry: e, propertyName: "EnableMicrosoftExtensionsConfigurationBinderSourceGenerator")
        );
    }

    [Fact]
    public async Task WhenEnableMicrosoftExtensionsConfigurationBinderSourceGeneratorIsDefinedErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><EnableMicrosoftExtensionsConfigurationBinderSourceGenerator>true</EnableMicrosoftExtensionsConfigurationBinderSourceGenerator></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(
            entries,
            static e =>
                IsPropertyError(entry: e, propertyName: "EnableMicrosoftExtensionsConfigurationBinderSourceGenerator")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // EnableConfigurationBindingGeneratorPolicy
    // CanCheck: packable or publishable projects (production registration)
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenEnableConfigurationBindingGeneratorPolicyPropertyIsCorrectAndProjectIsPackableOnlyNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable><IsPublishable>false</IsPublishable><EnableConfigurationBindingGenerator>true</EnableConfigurationBindingGenerator></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "EnableConfigurationBindingGenerator")
        );
    }

    [Fact]
    public async Task WhenEnableConfigurationBindingGeneratorPolicyPropertyIsAbsentAndProjectIsPackableOnlyErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable><IsPublishable>false</IsPublishable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(
            entries,
            static e => IsPropertyError(entry: e, propertyName: "EnableConfigurationBindingGenerator")
        );
    }

    [Fact]
    public async Task WhenEnableConfigurationBindingGeneratorPolicyPropertyIsCorrectAndProjectIsPublishableOnlyNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable><IsPublishable>true</IsPublishable><EnableConfigurationBindingGenerator>true</EnableConfigurationBindingGenerator></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "EnableConfigurationBindingGenerator")
        );
    }

    [Fact]
    public async Task WhenEnableConfigurationBindingGeneratorPolicyPropertyIsAbsentAndProjectIsPublishableOnlyErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable><IsPublishable>true</IsPublishable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(
            entries,
            static e => IsPropertyError(entry: e, propertyName: "EnableConfigurationBindingGenerator")
        );
    }

    [Fact]
    public async Task WhenEnableConfigurationBindingGeneratorPolicyPropertyIsAbsentAndIsPublishableIsAbsentErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(
            entries,
            static e => IsPropertyError(entry: e, propertyName: "EnableConfigurationBindingGenerator")
        );
    }

    [Fact]
    public async Task WhenEnableConfigurationBindingGeneratorPolicyCanCheckIsFalseBecauseNeitherPackableNorPublishableNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable><IsPublishable>false</IsPublishable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "EnableConfigurationBindingGenerator")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // EnablePackageValidationPolicy
    // CanCheck: packable projects
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenEnablePackageValidationPolicyPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable><EnablePackageValidation>true</EnablePackageValidation></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPackagingTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "EnablePackageValidation")
        );
    }

    [Fact]
    public async Task WhenEnablePackageValidationPolicyPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPackagingTrivialProjectChecks()
        );

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "EnablePackageValidation"));
    }

    [Fact]
    public async Task WhenEnablePackageValidationPolicyCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPackagingTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "EnablePackageValidation")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // GenerateSbomPolicy
    // CanCheck: packable projects
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenGenerateSbomPolicyPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable><GenerateSBOM>true</GenerateSBOM></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "GenerateSBOM")
        );
    }

    [Fact]
    public async Task WhenGenerateSbomPolicyPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "GenerateSBOM"));
    }

    [Fact]
    public async Task WhenGenerateSbomPolicyCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "GenerateSBOM")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // IncludeSymbolsPolicy
    // CanCheck: packable projects that are not dotnet tools
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenIncludeSymbolsPolicyPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable><IncludeSymbols>true</IncludeSymbols></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPackagingTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "IncludeSymbols")
        );
    }

    [Fact]
    public async Task WhenIncludeSymbolsPolicyPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPackagingTrivialProjectChecks()
        );

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "IncludeSymbols"));
    }

    [Fact]
    public async Task WhenIncludeSymbolsPolicyCanCheckIsFalseBecauseNotPackableNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPackagingTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "IncludeSymbols")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // OptimizationPreferencePolicy
    // CanCheck: packable projects
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenOptimizationPreferencePolicyPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable><OptimizationPreference>speed</OptimizationPreference></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "OptimizationPreference")
        );
    }

    [Fact]
    public async Task WhenOptimizationPreferencePolicyPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>true</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "OptimizationPreference"));
    }

    [Fact]
    public async Task WhenOptimizationPreferencePolicyCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPackable>false</IsPackable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "OptimizationPreference")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // TieredCompilationPolicy
    // CanCheck: publishable projects
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenTieredCompilationPolicyPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPublishable>true</IsPublishable><TieredCompilation>true</TieredCompilation></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "TieredCompilation")
        );
    }

    [Fact]
    public async Task WhenTieredCompilationPolicyPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPublishable>true</IsPublishable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "TieredCompilation"));
    }

    [Fact]
    public async Task WhenTieredCompilationPolicyCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPublishable>false</IsPublishable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "TieredCompilation")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // ValidateExecutableReferencesMatchSelfContainedPolicy
    // CanCheck: publishable projects
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenValidateExecutableReferencesMatchSelfContainedPolicyPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPublishable>true</IsPublishable><ValidateExecutableReferencesMatchSelfContained>true</ValidateExecutableReferencesMatchSelfContained></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPublishingTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e =>
                IsPropertyError(entry: e, propertyName: "ValidateExecutableReferencesMatchSelfContained")
        );
    }

    [Fact]
    public async Task WhenValidateExecutableReferencesMatchSelfContainedPolicyPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPublishable>true</IsPublishable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPublishingTrivialProjectChecks()
        );

        Assert.Contains(
            entries,
            static e => IsPropertyError(entry: e, propertyName: "ValidateExecutableReferencesMatchSelfContained")
        );
    }

    [Fact]
    public async Task WhenValidateExecutableReferencesMatchSelfContainedPolicyCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPublishable>false</IsPublishable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPublishingTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e =>
                IsPropertyError(entry: e, propertyName: "ValidateExecutableReferencesMatchSelfContained")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // MustEnableNullable
    // CanCheck: repositories where nullable is globally enforced
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenMustEnableNullablePropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><Nullable>enable</Nullable></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IRepositorySettings repositorySettings = GetSubstitute<IRepositorySettings>();
        repositorySettings.IsNullableGloballyEnforced.Returns(true);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(
            project: project,
            repositorySettings: repositorySettings
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "Nullable")
        );
    }

    [Fact]
    public async Task WhenMustEnableNullablePropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>");
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IRepositorySettings repositorySettings = GetSubstitute<IRepositorySettings>();
        repositorySettings.IsNullableGloballyEnforced.Returns(true);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(
            project: project,
            repositorySettings: repositorySettings
        );

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "Nullable"));
    }

    [Fact]
    public async Task WhenMustEnableNullableCanCheckIsFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>");
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IRepositorySettings repositorySettings = GetSubstitute<IRepositorySettings>();
        repositorySettings.IsNullableGloballyEnforced.Returns(false);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(
            project: project,
            repositorySettings: repositorySettings
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "Nullable")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // PublishableProjectsShouldEnableRequestDelegateGeneratorPolicy
    // CanCheck: publishable projects with an Exe output type
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenPublishableProjectsShouldEnableRequestDelegateGeneratorPolicyPropertyIsCorrectAndCanCheckIsTrueNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPublishable>true</IsPublishable><OutputType>Exe</OutputType><EnableRequestDelegateGenerator>true</EnableRequestDelegateGenerator></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPublishingTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "EnableRequestDelegateGenerator")
        );
    }

    [Fact]
    public async Task WhenPublishableProjectsShouldEnableRequestDelegateGeneratorPolicyPropertyIsAbsentAndCanCheckIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPublishable>true</IsPublishable><OutputType>Exe</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPublishingTrivialProjectChecks()
        );

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "EnableRequestDelegateGenerator"));
    }

    [Fact]
    public async Task WhenPublishableProjectsShouldEnableRequestDelegateGeneratorPolicyCanCheckIsFalseBecauseNotExeNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><IsPublishable>true</IsPublishable><OutputType>Library</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterPublishingTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "EnableRequestDelegateGenerator")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // TestHarnessExeProjectsMustSetIsTestProjectToFalse
    // CanCheck: projects named *.TestHarness with an Exe output type
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenTestHarnessExeProjectHasIsTestProjectFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><IsTestProject>false</IsTestProject></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "IsTestProject")
        );
    }

    [Fact]
    public async Task WhenTestHarnessExeProjectMissingIsTestProjectErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "IsTestProject"));
    }

    [Fact]
    public async Task WhenNonTestHarnessProjectIsSkippedByIsTestProjectCheckNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "IsTestProject")
        );
    }

    [Fact]
    public async Task WhenTestHarnessLibraryProjectIsSkippedByIsTestProjectCheckNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Library</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "IsTestProject")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // TestHarnessExeProjectsMustSetTestingPlatformDotnetTestSupportToFalse
    // CanCheck: projects named *.TestHarness with an Exe output type
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenTestHarnessExeProjectHasTestingPlatformDotnetTestSupportFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><TestingPlatformDotnetTestSupport>false</TestingPlatformDotnetTestSupport></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "TestingPlatformDotnetTestSupport")
        );
    }

    [Fact]
    public async Task WhenTestHarnessExeProjectMissingTestingPlatformDotnetTestSupportErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(
            entries,
            static e => IsPropertyError(entry: e, propertyName: "TestingPlatformDotnetTestSupport")
        );
    }

    [Fact]
    public async Task WhenNonTestHarnessProjectIsSkippedByTestingPlatformDotnetTestSupportCheckNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "TestingPlatformDotnetTestSupport")
        );
    }

    [Fact]
    public async Task WhenTestHarnessLibraryProjectIsSkippedByTestingPlatformDotnetTestSupportCheckNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Library</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "TestingPlatformDotnetTestSupport")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // TestHarnessExeProjectsMustSetIsTestingPlatformApplicationToFalse
    // CanCheck: projects named *.TestHarness with an Exe output type
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenTestHarnessExeProjectHasIsTestingPlatformApplicationFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><IsTestingPlatformApplication>false</IsTestingPlatformApplication></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "IsTestingPlatformApplication")
        );
    }

    [Fact]
    public async Task WhenTestHarnessExeProjectMissingIsTestingPlatformApplicationErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "IsTestingPlatformApplication"));
    }

    [Fact]
    public async Task WhenNonTestHarnessProjectIsSkippedByIsTestingPlatformApplicationCheckNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "IsTestingPlatformApplication")
        );
    }

    [Fact]
    public async Task WhenTestHarnessLibraryProjectIsSkippedByIsTestingPlatformApplicationCheckNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Library</OutputType></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredGeneralChecksAsync(project);

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "IsTestingPlatformApplication")
        );
    }

    // ──────────────────────────────────────────────────────────────
    // XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport
    // TestHarness Exe projects are excluded from this check
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenTestHarnessExeProjectWithIsTestProjectFalseAndPropertyDefinedNoErrorIsLoggedByXUnitCheckAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><IsTestProject>false</IsTestProject><TestingPlatformDotnetTestSupport>false</TestingPlatformDotnetTestSupport></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport> logger = new();
        XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    // ──────────────────────────────────────────────────────────────
    // XUnitV3ProjectsShouldDefineIsTestingPlatformApplication
    // TestHarness Exe projects are excluded from this check
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenTestHarnessExeProjectWithIsTestProjectFalseAndIsTestingPlatformApplicationDefinedNoErrorIsLoggedByXUnitCheckAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><OutputType>Exe</OutputType><IsTestProject>false</IsTestProject><IsTestingPlatformApplication>false</IsTestingPlatformApplication></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "MyProject.TestHarness", Folder: "/test", CsProjXml: doc);

        CapturingLogger<XUnitV3ProjectsShouldDefineIsTestingPlatformApplication> logger = new();
        XUnitV3ProjectsShouldDefineIsTestingPlatformApplication check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        Assert.DoesNotContain(collection: logger.Entries, filter: e => e.Level == LogLevel.Error);
    }

    // ──────────────────────────────────────────────────────────────
    // SuppressTrimAnalysisWarningsMustBeFalsePolicy
    // CanCheck: projects that set the SuppressTrimAnalysisWarnings property
    // ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task WhenSuppressTrimAnalysisWarningsMustBeFalsePolicyPropertyIsAbsentNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml("<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>");
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterStaticCodeAnalysisTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "SuppressTrimAnalysisWarnings")
        );
    }

    [Fact]
    public async Task WhenSuppressTrimAnalysisWarningsMustBeFalsePolicyPropertyIsFalseNoErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><SuppressTrimAnalysisWarnings>false</SuppressTrimAnalysisWarnings></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterStaticCodeAnalysisTrivialProjectChecks()
        );

        Assert.DoesNotContain(
            collection: entries,
            filter: static e => IsPropertyError(entry: e, propertyName: "SuppressTrimAnalysisWarnings")
        );
    }

    [Fact]
    public async Task WhenSuppressTrimAnalysisWarningsMustBeFalsePolicyPropertyIsTrueErrorIsLoggedAsync()
    {
        XmlDocument doc = new();
        doc.LoadXml(
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><SuppressTrimAnalysisWarnings>true</SuppressTrimAnalysisWarnings></PropertyGroup></Project>"
        );
        ProjectContext project = new(Name: "Test.csproj", Folder: "/test", CsProjXml: doc);

        IReadOnlyList<CapturedLogEntry> entries = await this.RunRegisteredChecksAsync(
            project: project,
            register: static services => services.RegisterStaticCodeAnalysisTrivialProjectChecks()
        );

        Assert.Contains(entries, static e => IsPropertyError(entry: e, propertyName: "SuppressTrimAnalysisWarnings"));
    }

    private ValueTask<IReadOnlyList<CapturedLogEntry>> RunRegisteredGeneralChecksAsync(in ProjectContext project)
    {
        return this.RunRegisteredGeneralChecksAsync(
            project: project,
            repositorySettings: GetSubstitute<IRepositorySettings>()
        );
    }

    private ValueTask<IReadOnlyList<CapturedLogEntry>> RunRegisteredGeneralChecksAsync(
        in ProjectContext project,
        IRepositorySettings repositorySettings
    )
    {
        return this.RunRegisteredChecksAsync(
            project: project,
            register: services => services.RegisterGeneralTrivialProjectChecks(repositorySettings)
        );
    }

    private async ValueTask<IReadOnlyList<CapturedLogEntry>> RunRegisteredChecksAsync(
        ProjectContext project,
        Func<IServiceCollection, IServiceCollection> register
    )
    {
        CapturingLogger logger = new();

        await using ServiceProvider serviceProvider = register(
                new ServiceCollection()
                    .AddSingleton<ILogger<SimplePropertyProjectCheckBase>>(logger)
                    .AddSingleton<ILogger<MustNotDefinePropertyProjectCheckBase>>(logger)
                    .AddSingleton<ILogger<ImportedFilePropertyProjectCheck>>(logger)
                    .AddSingleton(GetSubstitute<IProjectXmlLoader>())
            )
            .BuildServiceProvider();

        foreach (IProjectCheck check in serviceProvider.GetServices<IProjectCheck>())
        {
            await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());
        }

        return logger.Entries;
    }

    // Every registration also runs checks that always fire on these minimal projects, so assertions
    // must only consider errors for the property under test. Matching whole tokens stops one property
    // name matching another that contains it (e.g. TieredCompilation and TieredPGO share a prefix).
    private static bool IsPropertyError(in CapturedLogEntry entry, string propertyName)
    {
        return entry.Level == LogLevel.Error
            && entry.Message.Split(' ').Contains(value: propertyName, comparer: StringComparer.Ordinal);
    }
}
