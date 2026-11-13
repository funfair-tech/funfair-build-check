using System;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.Runner.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using Xunit;

namespace FunFair.BuildCheck.Runner.Tests;

public sealed class SelfTestTests : TestBase
{
    [Fact]
    public void SelfTestWithRealServiceProviderSucceeds()
    {
        SelfTestResult result = RunSelfTest(services => services.BuildServiceProvider());

        Assert.True(result.Succeeded, userMessage: result.Message);
        Assert.False(string.IsNullOrWhiteSpace(result.Message), userMessage: "Success message should not be empty");
    }

    [Fact]
    public void SelfTestWhenServiceProviderCannotBeBuiltFailsWithSingleLineMessage()
    {
        SelfTestResult result = RunSelfTest(_ =>
            throw new InvalidOperationException("Unable to resolve service\r\nfor type Example.")
        );

        Assert.False(result.Succeeded, userMessage: "Self-test should fail when the service provider cannot be built");
        Assert.Equal(expected: "Self-test failed: Unable to resolve service for type Example.", actual: result.Message);
    }

    [Fact]
    public void SelfTestWhenRequiredServiceIsMissingFails()
    {
        SelfTestResult result = RunSelfTest(RemoveTrackingLoggerAndBuild);

        Assert.False(result.Succeeded, userMessage: "Self-test should fail when a required service is missing");
        Assert.DoesNotContain(expectedSubstring: "\n", actualString: result.Message, StringComparison.Ordinal);
        Assert.StartsWith(
            expectedStartString: "Self-test failed: ",
            actualString: result.Message,
            StringComparison.Ordinal
        );
    }

    private static SelfTestResult RunSelfTest(Func<IServiceCollection, IServiceProvider> buildServiceProvider)
    {
        IFrameworkSettings frameworkSettings = GetSubstitute<IFrameworkSettings>();
        frameworkSettings.ProjectImport.Returns(string.Empty);
        frameworkSettings.DotNetAllowPreReleaseSdk.Returns(string.Empty);
        IProjectClassifier projectClassifier = GetSubstitute<IProjectClassifier>();

        return CheckRunner.SelfTest(
            frameworkSettings: frameworkSettings,
            projectClassifier: projectClassifier,
            buildServiceProvider: buildServiceProvider,
            logger: new CapturingLogger()
        );
    }

    private static IServiceProvider RemoveTrackingLoggerAndBuild(IServiceCollection services)
    {
        services.RemoveAll<ITrackingLogger>();

        return services.BuildServiceProvider();
    }
}
