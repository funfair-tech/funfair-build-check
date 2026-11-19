using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Settings;
using FunFair.BuildCheck.ProjectChecks.Tests.Helpers;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.Settings;

public sealed class DotNetToolsMustBeNativeAotPolicyTests : TestBase
{
    private static readonly IReadOnlyDictionary<string, string> CompliantToolProperties = new Dictionary<
        string,
        string
    >(StringComparer.Ordinal)
    {
        ["OutputType"] = "Exe",
        ["PackAsTool"] = "true",
        ["PublishAot"] = "true",
        ["IsAotCompatible"] = "true",
        ["EnableTrimAnalyzer"] = "true",
        ["EnableAotAnalyzer"] = "true",
        ["PublishTrimmed"] = "true",
        ["TrimMode"] = "full",
        ["RuntimeIdentifiers"] = "linux-x64;win-x64",
    };

    [Fact]
    public Task WhenNotAToolProjectWithNoAotSettingsNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            new Dictionary<string, string>(StringComparer.Ordinal) { ["OutputType"] = "Exe" }
        );

        return this.RunCheckAsync(project: project, expectedErrorFragments: []);
    }

    [Fact]
    public Task WhenPackAsToolFalseWithNoAotSettingsNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            new Dictionary<string, string>(StringComparer.Ordinal) { ["OutputType"] = "Exe", ["PackAsTool"] = "false" }
        );

        return this.RunCheckAsync(project: project, expectedErrorFragments: []);
    }

    [Fact]
    public Task WhenIdentifiedAsToolOnlyByToolCommandNameNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["OutputType"] = "Exe",
                ["IsTool"] = "true",
                ["ToolCommandName"] = "mytool",
            }
        );

        return this.RunCheckAsync(project: project, expectedErrorFragments: []);
    }

    [Fact]
    public Task WhenToolProjectHasAllRequiredSettingsNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(CompliantToolProperties);

        return this.RunCheckAsync(project: project, expectedErrorFragments: []);
    }

    [Fact]
    public Task WhenToolProjectHasAllRequiredSettingsWithToolPackageRuntimeIdentifiersNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            Without("RuntimeIdentifiers")
                .Append(KeyValuePair.Create(key: "ToolPackageRuntimeIdentifiers", value: "linux-x64;win-x64"))
                .ToDictionary(StringComparer.Ordinal)
        );

        return this.RunCheckAsync(project: project, expectedErrorFragments: []);
    }

    [Fact]
    public Task WhenToolProjectHasAllRequiredSettingsInDifferentCaseNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["OutputType"] = "Exe",
                ["PackAsTool"] = "True",
                ["PublishAot"] = "TRUE",
                ["IsAotCompatible"] = "True",
                ["EnableTrimAnalyzer"] = "TRUE",
                ["EnableAotAnalyzer"] = "True",
                ["PublishTrimmed"] = "TRUE",
                ["TrimMode"] = "Full",
                ["RuntimeIdentifiers"] = "linux-x64",
            }
        );

        return this.RunCheckAsync(project: project, expectedErrorFragments: []);
    }

    [Fact]
    public Task WhenToolProjectHasIsTrimmableTrueNoErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(With(name: "IsTrimmable", value: "true"));

        return this.RunCheckAsync(project: project, expectedErrorFragments: []);
    }

    [Theory]
    [InlineData("PublishAot", "true")]
    [InlineData("IsAotCompatible", "true")]
    [InlineData("EnableTrimAnalyzer", "true")]
    [InlineData("EnableAotAnalyzer", "true")]
    [InlineData("PublishTrimmed", "true")]
    [InlineData("TrimMode", "full")]
    public Task WhenToolProjectIsMissingRequiredPropertyErrorNamingPropertyIsLoggedAsync(
        string propertyName,
        string requiredValue
    )
    {
        ProjectContext project = BuildProjectContext(Without(propertyName).ToDictionary(StringComparer.Ordinal));

        return this.RunCheckAsync(project: project, expectedErrorFragments: [$"{propertyName} to {requiredValue}"]);
    }

    [Theory]
    [InlineData("PublishAot", "false", "true")]
    [InlineData("IsAotCompatible", "false", "true")]
    [InlineData("EnableTrimAnalyzer", "false", "true")]
    [InlineData("EnableAotAnalyzer", "false", "true")]
    [InlineData("PublishTrimmed", "false", "true")]
    [InlineData("TrimMode", "partial", "full")]
    [InlineData("TrimMode", "copyused", "full")]
    public Task WhenToolProjectHasWrongRequiredPropertyValueErrorNamingPropertyIsLoggedAsync(
        string propertyName,
        string value,
        string requiredValue
    )
    {
        ProjectContext project = BuildProjectContext(With(name: propertyName, value: value));

        return this.RunCheckAsync(project: project, expectedErrorFragments: [$"{propertyName} to {requiredValue}"]);
    }

    [Theory]
    [InlineData("false")]
    [InlineData("False")]
    public Task WhenToolProjectHasIsTrimmableFalseErrorIsLoggedAsync(string value)
    {
        ProjectContext project = BuildProjectContext(With(name: "IsTrimmable", value: value));

        return this.RunCheckAsync(project: project, expectedErrorFragments: ["IsTrimmable to false"]);
    }

    [Fact]
    public Task WhenToolProjectHasNoRuntimeIdentifiersErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            Without("RuntimeIdentifiers").ToDictionary(StringComparer.Ordinal)
        );

        return this.RunCheckAsync(
            project: project,
            expectedErrorFragments: ["ToolPackageRuntimeIdentifiers or RuntimeIdentifiers"]
        );
    }

    [Fact]
    public Task WhenToolProjectHasEmptyRuntimeIdentifiersErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(With(name: "RuntimeIdentifiers", value: ""));

        return this.RunCheckAsync(
            project: project,
            expectedErrorFragments: ["ToolPackageRuntimeIdentifiers or RuntimeIdentifiers"]
        );
    }

    [Fact]
    public Task WhenToolProjectHasOnlySingularRuntimeIdentifierErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(
            Without("RuntimeIdentifiers")
                .Append(KeyValuePair.Create(key: "RuntimeIdentifier", value: "linux-x64"))
                .ToDictionary(StringComparer.Ordinal)
        );

        return this.RunCheckAsync(
            project: project,
            expectedErrorFragments: ["ToolPackageRuntimeIdentifiers or RuntimeIdentifiers"]
        );
    }

    [Fact]
    public Task WhenToolProjectHasNoAotSettingsEveryMissingPropertyIsReportedAsync()
    {
        ProjectContext project = BuildProjectContext(
            new Dictionary<string, string>(StringComparer.Ordinal) { ["OutputType"] = "Exe", ["PackAsTool"] = "true" }
        );

        return this.RunCheckAsync(
            project: project,
            expectedErrorFragments:
            [
                "PublishAot to true",
                "IsAotCompatible to true",
                "EnableTrimAnalyzer to true",
                "EnableAotAnalyzer to true",
                "PublishTrimmed to true",
                "TrimMode to full",
                "ToolPackageRuntimeIdentifiers or RuntimeIdentifiers",
            ]
        );
    }

    [Theory]
    [InlineData("true")]
    [InlineData("True")]
    public Task WhenToolProjectOptsOutWithReasonNoErrorIsLoggedAsync(string optOut)
    {
        ProjectContext project = BuildProjectContext(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["OutputType"] = "Exe",
                ["PackAsTool"] = "true",
                ["BuildCheckAllowNonAotTool"] = optOut,
                ["BuildCheckAllowNonAotToolReason"] = "Built on Roslyn which is not AOT compatible",
            }
        );

        return this.RunCheckAsync(project: project, expectedErrorFragments: []);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public Task WhenToolProjectOptsOutWithoutReasonErrorIsLoggedAsync(string? reason)
    {
        Dictionary<string, string> properties = new(Without("PublishAot"), StringComparer.Ordinal)
        {
            ["BuildCheckAllowNonAotTool"] = "true",
        };

        if (reason is not null)
        {
            properties["BuildCheckAllowNonAotToolReason"] = reason;
        }

        ProjectContext project = BuildProjectContext(properties);

        return this.RunCheckAsync(
            project: project,
            expectedErrorFragments: ["BuildCheckAllowNonAotToolReason is missing or empty", "PublishAot to true"]
        );
    }

    [Fact]
    public Task WhenToolProjectOptsOutWithoutReasonButIsOtherwiseCompliantOnlyReasonErrorIsLoggedAsync()
    {
        ProjectContext project = BuildProjectContext(With(name: "BuildCheckAllowNonAotTool", value: "true"));

        return this.RunCheckAsync(
            project: project,
            expectedErrorFragments: ["BuildCheckAllowNonAotToolReason is missing or empty"]
        );
    }

    [Fact]
    public Task WhenToolProjectHasReasonButOptOutFalseRequiredPropertiesAreStillCheckedAsync()
    {
        ProjectContext project = BuildProjectContext(
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["OutputType"] = "Exe",
                ["PackAsTool"] = "true",
                ["BuildCheckAllowNonAotTool"] = "false",
                ["BuildCheckAllowNonAotToolReason"] = "Not actually opted out",
                ["IsAotCompatible"] = "true",
                ["EnableTrimAnalyzer"] = "true",
                ["EnableAotAnalyzer"] = "true",
                ["PublishTrimmed"] = "true",
                ["TrimMode"] = "full",
                ["RuntimeIdentifiers"] = "linux-x64",
            }
        );

        return this.RunCheckAsync(project: project, expectedErrorFragments: ["PublishAot to true"]);
    }

    [Fact]
    public Task WhenToolProjectHasReasonWithoutOptOutRequiredPropertiesAreStillCheckedAsync()
    {
        ProjectContext project = BuildProjectContext(
            Without("PublishTrimmed")
                .Append(
                    KeyValuePair.Create(
                        key: "BuildCheckAllowNonAotToolReason",
                        value: "Reason without the opt-out flag"
                    )
                )
                .ToDictionary(StringComparer.Ordinal)
        );

        return this.RunCheckAsync(project: project, expectedErrorFragments: ["PublishTrimmed to true"]);
    }

    private async Task RunCheckAsync(ProjectContext project, IReadOnlyList<string> expectedErrorFragments)
    {
        CapturingLogger<DotNetToolsMustBeNativeAotPolicy> logger = new();
        DotNetToolsMustBeNativeAotPolicy check = new(logger: logger);

        await check.CheckAsync(project: project, cancellationToken: this.CancellationToken());

        IReadOnlyList<string> errors = [.. logger.Entries.Where(e => e.Level == LogLevel.Error).Select(e => e.Message)];

        Assert.Equal(expected: expectedErrorFragments.Count, actual: errors.Count);

        foreach (string fragment in expectedErrorFragments)
        {
            Assert.Contains(collection: errors, filter: message =>
                message.Contains(value: fragment, comparisonType: StringComparison.Ordinal)
            );
        }
    }

    private static IEnumerable<KeyValuePair<string, string>> Without(string name)
    {
        return CompliantToolProperties.Where(p => !StringComparer.Ordinal.Equals(x: p.Key, y: name));
    }

    private static Dictionary<string, string> With(string name, string value)
    {
        Dictionary<string, string> properties = new(CompliantToolProperties, StringComparer.Ordinal) { [name] = value };

        return properties;
    }

    private static ProjectContext BuildProjectContext(IReadOnlyDictionary<string, string> properties)
    {
        XmlDocument doc = new();
        XmlElement projectElement = doc.CreateElement("Project");
        projectElement.SetAttribute(name: "Sdk", value: "Microsoft.NET.Sdk");
        doc.AppendChild(projectElement);

        XmlElement propertyGroup = doc.CreateElement("PropertyGroup");
        projectElement.AppendChild(propertyGroup);

        foreach (KeyValuePair<string, string> property in properties)
        {
            XmlElement element = doc.CreateElement(property.Key);
            element.InnerText = property.Value;
            propertyGroup.AppendChild(element);
        }

        return new(Name: "MyTool.csproj", Folder: "/test", CsProjXml: doc);
    }
}
