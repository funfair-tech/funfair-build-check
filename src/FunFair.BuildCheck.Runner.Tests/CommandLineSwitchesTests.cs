using FunFair.Test.Common;
using Xunit;

namespace FunFair.BuildCheck.Runner.Tests;

public sealed class CommandLineSwitchesTests : TestBase
{
    [Theory]
    [InlineData("--self-test")]
    [InlineData("--SELF-TEST")]
    public static void SelfTestSwitchIsRecognisedWithoutSolution(string arg)
    {
        Assert.True(CommandLineSwitches.IsSelfTest([arg]), userMessage: "Self-test switch should be recognised");
    }

    [Fact]
    public void SelfTestSwitchIsNotRecognisedWhenAbsent()
    {
        Assert.False(
            CommandLineSwitches.IsSelfTest(["-Solution", "test.slnx"]),
            userMessage: "Self-test switch should not be recognised"
        );
    }

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    [InlineData("-H")]
    public static void HelpSwitchIsRecognised(string arg)
    {
        Assert.True(CommandLineSwitches.IsHelp([arg]), userMessage: "Help switch should be recognised");
    }

    [Fact]
    public void HelpSwitchIsNotRecognisedWhenAbsent()
    {
        Assert.False(CommandLineSwitches.IsHelp(["--self-test"]), userMessage: "Help switch should not be recognised");
    }
}
