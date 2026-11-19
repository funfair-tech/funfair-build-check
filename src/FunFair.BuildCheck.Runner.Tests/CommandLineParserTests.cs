using FunFair.Test.Common;
using Xunit;

namespace FunFair.BuildCheck.Runner.Tests;

public sealed class CommandLineParserTests : TestBase
{
    [Theory]
    [InlineData("-Solution", "-WarningAsErrors", "-PreReleaseBuild")]
    [InlineData("--solution", "--warning-as-errors", "--pre-release-build")]
    [InlineData("--Solution", "--WarningAsErrors", "--PreReleaseBuild")]
    [InlineData("-solution", "-warningaserrors", "-prereleasebuild")]
    [InlineData("--SOLUTION", "--WARNING-AS-ERRORS", "--PRE-RELEASE-BUILD")]
    public static void OptionsAreParsed(
        string solutionOption,
        string warningAsErrorsOption,
        string preReleaseBuildOption
    )
    {
        CommandLineOptions? options = CommandLineParser.Parse([
            solutionOption,
            "test.slnx",
            warningAsErrorsOption,
            "true",
            preReleaseBuildOption,
            "false",
        ]);

        Assert.Equal(
            new CommandLineOptions(Solution: "test.slnx", WarningAsErrors: "true", PreReleaseBuild: "false"),
            options
        );
    }

    [Fact]
    public void TemplateInvocationStillParses()
    {
        // The exact argument list the funfair-server-template dotnet-build-check action passes today.
        CommandLineOptions? options = CommandLineParser.Parse([
            "-Solution",
            "./Example.slnx",
            "-WarningAsErrors",
            "true",
            "-PreReleaseBuild",
            "true",
        ]);

        Assert.Equal(
            new CommandLineOptions(Solution: "./Example.slnx", WarningAsErrors: "true", PreReleaseBuild: "true"),
            options
        );
    }

    [Fact]
    public void MissingOptionsDefaultToEmpty()
    {
        CommandLineOptions? options = CommandLineParser.Parse([]);

        Assert.Equal(
            new CommandLineOptions(
                Solution: string.Empty,
                WarningAsErrors: string.Empty,
                PreReleaseBuild: string.Empty
            ),
            options
        );
    }

    [Fact]
    public void UnknownOptionIsRejected()
    {
        CommandLineOptions? options = CommandLineParser.Parse(["-Solution", "test.slnx", "-Unknown", "value"]);

        Assert.Null(options);
    }

    [Theory]
    [InlineData("-Solution")]
    [InlineData("-WarningAsErrors")]
    [InlineData("-PreReleaseBuild")]
    public static void OptionWithoutValueIsRejected(string option)
    {
        CommandLineOptions? options = CommandLineParser.Parse([option]);

        Assert.Null(options);
    }
}
