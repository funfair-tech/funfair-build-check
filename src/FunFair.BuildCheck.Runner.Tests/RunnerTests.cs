using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages;
using FunFair.BuildCheck.Runner.Services;
using FunFair.BuildCheck.Runner.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

namespace FunFair.BuildCheck.Runner.Tests;

public sealed class RunnerTests : TestBase
{
    [Fact]
    public Task CheckAsyncThrowsArgumentOutOfRangeExceptionForNonSolutionFileAsync()
    {
        IFrameworkSettings frameworkSettings = GetSubstitute<IFrameworkSettings>();
        frameworkSettings.ProjectImport.Returns(string.Empty);
        frameworkSettings.DotNetAllowPreReleaseSdk.Returns(string.Empty);
        IProjectClassifier projectClassifier = GetSubstitute<IProjectClassifier>();
        ICheckConfiguration checkConfiguration = new CheckConfiguration(
            PreReleaseBuild: false,
            AllowPackageVersionMismatch: false
        );
        CapturingLogger logger = new();

        return Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            CheckRunner
                .CheckAsync(
                    solutionFileName: "test.txt",
                    warningsAsErrors: false,
                    frameworkSettings: frameworkSettings,
                    projectClassifier: projectClassifier,
                    checkConfiguration: checkConfiguration,
                    buildServiceProvider: StripChecksAndBuild,
                    logger: logger,
                    cancellationToken: this.CancellationToken()
                )
                .AsTask()
        );
    }

    [Fact]
    public async Task CheckAsyncWithEmptyLegacySolutionFileReturnsNoErrorsAsync()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        try
        {
            string slnPath = Path.Combine(tempDir, "test.sln");
            await File.WriteAllTextAsync(
                slnPath,
                "Microsoft Visual Studio Solution File, Format Version 12.00\n",
                this.CancellationToken()
            );

            int result = await this.RunCheckAsync(slnPath);

            Assert.Equal(expected: 0, actual: result);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task CheckAsyncWithEmptySlnxSolutionFileReturnsNoErrorsAsync()
    {
        int result = await this.RunEmptySlnxCheckAsync();

        Assert.Equal(expected: 0, actual: result);
    }

    [Fact]
    public async Task CheckAsyncWithSlnxSolutionHavingProjectCoversProjectCheckPathAsync()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        try
        {
            string slnxPath = Path.Combine(tempDir, "test.slnx");
            await File.WriteAllTextAsync(
                slnxPath,
                "<Solution><Project Path=\"Proj.csproj\" /></Solution>",
                this.CancellationToken()
            );

            string projPath = Path.Combine(tempDir, "Proj.csproj");
            await File.WriteAllTextAsync(projPath, "<Project></Project>", this.CancellationToken());

            int result = await this.RunCheckAsync(slnxPath);

            Assert.Equal(expected: 0, actual: result);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    private ValueTask<int> RunCheckAsync(
        string solutionFileName,
        Action<IProjectClassifier>? configureProjectClassifier = null,
        Func<IServiceCollection, IServiceProvider>? buildServiceProvider = null
    )
    {
        IFrameworkSettings frameworkSettings = GetSubstitute<IFrameworkSettings>();
        frameworkSettings.ProjectImport.Returns(string.Empty);
        frameworkSettings.DotNetAllowPreReleaseSdk.Returns(string.Empty);
        IProjectClassifier projectClassifier = GetSubstitute<IProjectClassifier>();
        configureProjectClassifier?.Invoke(projectClassifier);
        ICheckConfiguration checkConfiguration = new CheckConfiguration(
            PreReleaseBuild: false,
            AllowPackageVersionMismatch: false
        );
        CapturingLogger logger = new();

        return CheckRunner.CheckAsync(
            solutionFileName: solutionFileName,
            warningsAsErrors: false,
            frameworkSettings: frameworkSettings,
            projectClassifier: projectClassifier,
            checkConfiguration: checkConfiguration,
            buildServiceProvider: buildServiceProvider ?? StripChecksAndBuild,
            logger: logger,
            cancellationToken: this.CancellationToken()
        );
    }

    private async ValueTask<int> RunEmptySlnxCheckAsync(
        Action<IProjectClassifier>? configureProjectClassifier = null,
        Func<IServiceCollection, IServiceProvider>? buildServiceProvider = null
    )
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        try
        {
            string slnxPath = Path.Combine(tempDir, "test.slnx");
            await File.WriteAllTextAsync(slnxPath, "<Solution></Solution>", this.CancellationToken());

            return await this.RunCheckAsync(
                slnxPath,
                configureProjectClassifier: configureProjectClassifier,
                buildServiceProvider: buildServiceProvider
            );
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task CheckAsyncWithLegacySolutionWithProjectReferenceReturnsNoErrorsAsync()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        try
        {
            string slnPath = Path.Combine(tempDir, "test.sln");
            await File.WriteAllTextAsync(
                slnPath,
                "Microsoft Visual Studio Solution File, Format Version 12.00\r\nProject(\"{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}\") = \"Proj\", \"Proj.csproj\", \"{12345678-1234-1234-1234-123456789ABC}\"\r\nEndProject",
                this.CancellationToken()
            );
            await File.WriteAllTextAsync(
                Path.Combine(tempDir, "Proj.csproj"),
                "<Project></Project>",
                this.CancellationToken()
            );

            int result = await this.RunCheckAsync(slnPath);

            Assert.Equal(expected: 0, actual: result);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task CheckAsyncWithSlnxHavingNoBasePathThrowsAsync()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);
        string originalDir = Environment.CurrentDirectory;

        try
        {
            const string slnxFileName = "test.slnx";
            await File.WriteAllTextAsync(
                Path.Combine(tempDir, slnxFileName),
                "<Solution></Solution>",
                this.CancellationToken()
            );

            Environment.CurrentDirectory = tempDir;

            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => this.RunCheckAsync(slnxFileName).AsTask());
        }
        finally
        {
            Environment.CurrentDirectory = originalDir;
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task CheckAsyncInvokesRegisteredSolutionCheckAsync()
    {
        ISolutionCheck solutionCheck = GetSubstitute<ISolutionCheck>();

        int result = await this.RunEmptySlnxCheckAsync(buildServiceProvider: services =>
            KeepSolutionCheckAndBuild(services, solutionCheck)
        );

        Assert.Equal(expected: 0, actual: result);
        await solutionCheck.Received(1).CheckAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CheckAsyncInvokesRegisteredProjectCheckAsync()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        try
        {
            string slnxPath = Path.Combine(tempDir, "test.slnx");
            await File.WriteAllTextAsync(
                slnxPath,
                "<Solution><Project Path=\"Proj.csproj\" /></Solution>",
                this.CancellationToken()
            );

            string projPath = Path.Combine(tempDir, "Proj.csproj");
            await File.WriteAllTextAsync(projPath, "<Project></Project>", this.CancellationToken());

            IProjectCheck projectCheck = GetSubstitute<IProjectCheck>();

            int result = await this.RunCheckAsync(slnxPath, buildServiceProvider: services =>
                KeepProjectCheckAndBuild(services, projectCheck)
            );

            Assert.Equal(expected: 0, actual: result);
            await projectCheck.Received(1).CheckAsync(Arg.Any<ProjectContext>(), Arg.Any<CancellationToken>());
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task CheckAsyncWithLegacySolutionHavingNoBasePathReturnsZeroAsync()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);
        string originalDir = Environment.CurrentDirectory;

        try
        {
            const string slnFileName = "test.sln";
            await File.WriteAllTextAsync(Path.Combine(tempDir, slnFileName), string.Empty, this.CancellationToken());

            Environment.CurrentDirectory = tempDir;

            int result = await this.RunCheckAsync(slnFileName);

            Assert.Equal(expected: 0, actual: result);
        }
        finally
        {
            Environment.CurrentDirectory = originalDir;
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task CheckAsyncWithProjectHavingEmptyFileNameLogsErrorAsync()
    {
        int result = await this.RunEmptySlnxCheckAsync(buildServiceProvider: StripChecksAndBuildWithEmptyPathProject);

        Assert.Equal(expected: 1, actual: result);
    }

    [Fact]
    public async Task RepositorySettingsDelegatesToFrameworkSettingsAsync()
    {
        IFrameworkSettings frameworkSettings = GetSubstitute<IFrameworkSettings>();
        frameworkSettings.IsNullableGloballyEnforced.Returns(true);
        frameworkSettings.ProjectImport.Returns("TestProjectImport");
        frameworkSettings.DotnetPackable.Returns("true");
        frameworkSettings.DotnetPublishable.Returns("false");
        frameworkSettings.DotnetTargetFramework.Returns("net10.0");
        frameworkSettings.DotNetSdkVersion.Returns("10.0.300");
        frameworkSettings.DotNetAllowPreReleaseSdk.Returns("false");
        frameworkSettings.XmlDocumentationRequired.Returns(true);

        IProjectClassifier projectClassifier = GetSubstitute<IProjectClassifier>();

        (IRepositorySettings settings, _) = await this.CaptureRepositorySettingsAsync(
            frameworkSettings: frameworkSettings,
            projectClassifier: projectClassifier
        );

        Assert.True(
            settings.IsNullableGloballyEnforced,
            userMessage: "IsNullableGloballyEnforced should delegate to IFrameworkSettings"
        );
        Assert.Equal(expected: "TestProjectImport", actual: settings.ProjectImport);
        Assert.Equal(expected: "true", actual: settings.DotnetPackable);
        Assert.Equal(expected: "false", actual: settings.DotnetPublishable);
        Assert.Equal(expected: "net10.0", actual: settings.DotnetTargetFramework);
        Assert.Equal(expected: "10.0.300", actual: settings.DotNetSdkVersion);
        Assert.Equal(expected: "false", actual: settings.DotNetAllowPreReleaseSdk);
        Assert.True(
            settings.XmlDocumentationRequired,
            userMessage: "XmlDocumentationRequired should delegate to IFrameworkSettings"
        );
    }

    [Fact]
    public async Task RepositorySettingsSolutionDirectoryIsTheDirectoryContainingTheSolutionAsync()
    {
        (IRepositorySettings settings, string solutionDirectory) = await this.CaptureRepositorySettingsAsync(
            frameworkSettings: GetSubstitute<IFrameworkSettings>(),
            projectClassifier: GetSubstitute<IProjectClassifier>()
        );

        Assert.Equal(expected: Path.GetFullPath(solutionDirectory), actual: settings.SolutionDirectory);
    }

    private async ValueTask<(IRepositorySettings Settings, string SolutionDirectory)> CaptureRepositorySettingsAsync(
        IFrameworkSettings frameworkSettings,
        IProjectClassifier projectClassifier
    )
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        try
        {
            string slnxPath = Path.Combine(tempDir, "test.slnx");
            await File.WriteAllTextAsync(slnxPath, "<Solution></Solution>", this.CancellationToken());

            IRepositorySettings? capturedSettings = null;
            CapturingLogger logger = new();

            await CheckRunner.CheckAsync(
                solutionFileName: slnxPath,
                warningsAsErrors: false,
                frameworkSettings: frameworkSettings,
                projectClassifier: projectClassifier,
                checkConfiguration: new CheckConfiguration(PreReleaseBuild: false, AllowPackageVersionMismatch: false),
                buildServiceProvider: CaptureSettingsAndBuild,
                logger: logger,
                cancellationToken: this.CancellationToken()
            );

            return (
                capturedSettings ?? throw new InvalidOperationException("Repository settings were not captured"),
                tempDir
            );

            IServiceProvider CaptureSettingsAndBuild(IServiceCollection services)
            {
                IServiceProvider sp = StripChecksAndBuild(services);
                capturedSettings = sp.GetRequiredService<IRepositorySettings>();

                return sp;
            }
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    public static IEnumerable<object[]> SetupBranchProjectClassifierConfigurations()
    {
        yield return
        [
            (Action<IProjectClassifier>)(
                projectClassifier =>
                    projectClassifier.IsCodeAnalysisSolution(Arg.Any<IReadOnlyList<SolutionProject>>()).Returns(true)
            ),
        ];
        yield return
        [
            (Action<IProjectClassifier>)(
                projectClassifier =>
                    MockProjectClassifierIsEnumSourceGeneratorSolution(
                        projectClassifier,
                        isEnumSourceGeneratorSolution: true
                    )
            ),
        ];
        yield return
        [
            (Action<IProjectClassifier>)(
                projectClassifier => MockProjectClassifierIsUnitTestBase(projectClassifier, isUnitTestBase: true)
            ),
        ];
    }

    [Theory]
    [MemberData(nameof(SetupBranchProjectClassifierConfigurations))]
    public async Task CheckAsyncCoversSetupBranchAsync(Action<IProjectClassifier> configureProjectClassifier)
    {
        int result = await this.RunEmptySlnxCheckAsync(configureProjectClassifier: configureProjectClassifier);

        Assert.Equal(expected: 0, actual: result);
    }

    [Theory]
    [InlineData("Microsoft.SourceLink.GitHub", false)]
    [InlineData("Microsoft.SourceLink.GitHub", true)]
    [InlineData("SecurityCodeScan.VS2019", false)]
    [InlineData("SecurityCodeScan.VS2019", true)]
    [InlineData("SourceLink.Create.CommandLine", false)]
    [InlineData("SourceLink.Create.CommandLine", true)]
    public async Task CheckAsyncReportsDeprecatedPackageWhetherOrNotUnitTestBaseAsync(
        string packageId,
        bool isUnitTestBase
    )
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        try
        {
            string slnxPath = Path.Combine(tempDir, "test.slnx");
            await File.WriteAllTextAsync(
                slnxPath,
                "<Solution><Project Path=\"Proj.csproj\" /></Solution>",
                this.CancellationToken()
            );
            await File.WriteAllTextAsync(
                Path.Combine(tempDir, "Proj.csproj"),
                $"<Project><ItemGroup><PackageReference Include=\"{packageId}\" Version=\"1.0.0\" /></ItemGroup></Project>",
                this.CancellationToken()
            );

            int result = await this.RunCheckAsync(
                slnxPath,
                configureProjectClassifier: projectClassifier =>
                    MockProjectClassifierIsUnitTestBase(projectClassifier, isUnitTestBase: isUnitTestBase),
                buildServiceProvider: KeepDeprecatedPackageChecksAndBuild
            );

            Assert.Equal(expected: 1, actual: result);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Theory]
    [InlineData(false, "SomeOtherPackage", 1)]
    [InlineData(false, "Credfeto.Enumeration.Source.Generation", 0)]
    [InlineData(true, "SomeOtherPackage", 0)]
    public async Task CheckAsyncRequiresEnumSourceGeneratorPackageOutsideTheGeneratorsOwnSolutionAsync(
        bool isEnumSourceGeneratorSolution,
        string packageId,
        int expectedErrors
    )
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        try
        {
            string slnxPath = Path.Combine(tempDir, "test.slnx");
            await File.WriteAllTextAsync(
                slnxPath,
                "<Solution><Project Path=\"Proj.csproj\" /></Solution>",
                this.CancellationToken()
            );
            await File.WriteAllTextAsync(
                Path.Combine(tempDir, "Proj.csproj"),
                $"<Project><ItemGroup><PackageReference Include=\"{packageId}\" Version=\"1.0.0\" PrivateAssets=\"All\" ExcludeAssets=\"runtime\" /></ItemGroup></Project>",
                this.CancellationToken()
            );

            int result = await this.RunCheckAsync(
                slnxPath,
                configureProjectClassifier: projectClassifier =>
                    MockProjectClassifierIsEnumSourceGeneratorSolution(
                        projectClassifier,
                        isEnumSourceGeneratorSolution: isEnumSourceGeneratorSolution
                    ),
                buildServiceProvider: KeepEnumSourceGeneratorCheckAndBuild
            );

            Assert.Equal(expected: expectedErrors, actual: result);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task SetupProjectChecksRegistersEnumSourceGeneratorCheckOnlyOutsideTheGeneratorsOwnSolutionAsync(
        bool isEnumSourceGeneratorSolution,
        bool expectedRegistered
    )
    {
        bool registered = !expectedRegistered;

        await this.RunEmptySlnxCheckAsync(
            configureProjectClassifier: projectClassifier =>
                MockProjectClassifierIsEnumSourceGeneratorSolution(
                    projectClassifier,
                    isEnumSourceGeneratorSolution: isEnumSourceGeneratorSolution
                ),
            buildServiceProvider: CaptureRegistrationAndBuild
        );

        Assert.Equal(expected: expectedRegistered, actual: registered);

        IServiceProvider CaptureRegistrationAndBuild(IServiceCollection services)
        {
            registered = services.Any(IsEnumSourceGeneratorCheck);

            return StripChecksAndBuild(services);
        }
    }

    private static void MockProjectClassifierIsUnitTestBase(IProjectClassifier projectClassifier, bool isUnitTestBase)
    {
        projectClassifier.IsUnitTestBase(Arg.Any<IReadOnlyList<SolutionProject>>()).Returns(isUnitTestBase);
    }

    private static void MockProjectClassifierIsEnumSourceGeneratorSolution(
        IProjectClassifier projectClassifier,
        bool isEnumSourceGeneratorSolution
    )
    {
        projectClassifier
            .IsEnumSourceGeneratorSolution(Arg.Any<IReadOnlyList<SolutionProject>>())
            .Returns(isEnumSourceGeneratorSolution);
    }

    private static bool IsEnumSourceGeneratorCheck(ServiceDescriptor descriptor)
    {
        return descriptor.ServiceType == typeof(IProjectCheck)
            && descriptor.ImplementationType == typeof(MustHaveEnumSourceGeneratorAnalyzerPackage);
    }

    private static IServiceProvider KeepEnumSourceGeneratorCheckAndBuild(IServiceCollection services)
    {
        RemoveChecks(services, keep: IsEnumSourceGeneratorCheck);

        return services.BuildServiceProvider();
    }

    private static IServiceProvider StripChecksAndBuild(IServiceCollection services)
    {
        RemoveChecks(services);

        return services.BuildServiceProvider();
    }

    private static IServiceProvider KeepSolutionCheckAndBuild(IServiceCollection services, ISolutionCheck solutionCheck)
    {
        RemoveChecks(services);
        services.AddSingleton(solutionCheck);

        return services.BuildServiceProvider();
    }

    private static IServiceProvider KeepProjectCheckAndBuild(IServiceCollection services, IProjectCheck projectCheck)
    {
        RemoveChecks(services);
        services.AddSingleton(projectCheck);

        return services.BuildServiceProvider();
    }

    private static IServiceProvider KeepDeprecatedPackageChecksAndBuild(IServiceCollection services)
    {
        RemoveChecks(services, keep: s =>
            s.ImplementationType == typeof(MustNotReferenceSecurityCodeScan)
            || s.ImplementationType == typeof(MustNotReferenceSourceLinkPackages)
        );

        return services.BuildServiceProvider();
    }

    private static void RemoveChecks(IServiceCollection services, Func<ServiceDescriptor, bool>? keep = null)
    {
        ServiceDescriptor[] toRemove =
        [
            .. services.Where(s =>
                (s.ServiceType == typeof(ISolutionCheck) || s.ServiceType == typeof(IProjectCheck))
                && keep?.Invoke(s) != true
            ),
        ];

        foreach (ServiceDescriptor descriptor in toRemove)
        {
            services.Remove(descriptor);
        }
    }

    private static IServiceProvider StripChecksAndBuildWithEmptyPathProject(IServiceCollection services)
    {
        ServiceDescriptor? existingProjects = services.FirstOrDefault(s =>
            s.ServiceType == typeof(IReadOnlyList<SolutionProject>)
        );

        if (existingProjects is not null)
        {
            services.Remove(existingProjects);
        }

        services.AddSingleton<IReadOnlyList<SolutionProject>>([
            new(FileName: string.Empty, DisplayName: "InvalidProject"),
        ]);

        return StripChecksAndBuild(services);
    }
}
