using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers.LoggingExtensions;
using FunFair.BuildCheck.ProjectChecks.Models;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Helpers;

internal static class ProjectValueHelpers
{
    private static readonly IReadOnlyList<string> PackagesForTestProjectDetection =
    [
        "xunit",
        "xunit.v3",
        "NSubstitute",
        "FunFair.Test.Common",
    ];

    public static bool IsDotNetTool(in this ProjectContext project)
    {
        XmlNode? outputTypeNode = project.CsProjXml.SelectSingleNode("/Project/PropertyGroup/PackAsTool");

        if (outputTypeNode is not null)
        {
            return !string.IsNullOrWhiteSpace(outputTypeNode.InnerText)
                && StringComparer.OrdinalIgnoreCase.Equals(x: outputTypeNode.InnerText, y: "True");
        }

        return false;
    }

    public static string GetSdk(in this ProjectContext project)
    {
        XmlElement? projectElement = project.CsProjXml.SelectSingleNode("/Project") as XmlElement;

        if (projectElement is not null)
        {
            return projectElement.GetAttribute("Sdk");
        }

        return string.Empty;
    }

    public static bool ReferencesPackage(in this ProjectContext project, string packageName, ILogger logger)
    {
        return project
            .ReferencedPackages(logger)
            .Any(x => StringComparer.OrdinalIgnoreCase.Equals(x: x, y: packageName));
    }

    public static PackageReference? GetNamedReferencedPackage(
        in this ProjectContext project,
        string packageId,
        ILogger logger
    )
    {
        PackageReference package = project
            .ReferencedPackageElements(logger)
            .FirstOrDefault(package => MatchingPackage(package: package, packageId: packageId));

        return MatchingPackage(package: package, packageId: packageId) ? package : null;
    }

    private static bool MatchingPackage(in PackageReference package, string packageId)
    {
        return StringComparer.OrdinalIgnoreCase.Equals(x: package.Id, y: packageId);
    }

    public static IEnumerable<PackageReference> ReferencedPackageElements(this ProjectContext project, ILogger logger)
    {
        foreach (XmlElement reference in ProjectDataCache.Get(project.CsProjXml).PackageReferenceNodes)
        {
            Dictionary<string, string> attributes = reference
                .Attributes.OfType<XmlAttribute>()
                .ToDictionary(
                    keySelector: k => k.Name,
                    elementSelector: v => v.Value,
                    comparer: StringComparer.Ordinal
                );

            if (
                !attributes.TryGetValue(key: "Include", out string? packageName)
                || string.IsNullOrWhiteSpace(packageName)
            )
            {
                logger.ContainsBadReferenceToPackages(project.Name);

                continue;
            }

            yield return new(Id: packageName, Attributes: attributes, Element: reference);
        }
    }

    public static IEnumerable<string> ReferencedPackages(in this ProjectContext project, ILogger logger)
    {
        return project.ReferencedPackageElements(logger).Select(p => p.Id);
    }

    public static bool ReferencesAnyOfPackages(
        in this ProjectContext project,
        IReadOnlyList<string> packages,
        ILogger logger
    )
    {
        return project
            .ReferencedPackages(logger)
            .Any(packageId =>
                packages.Any(candidate => StringComparer.OrdinalIgnoreCase.Equals(x: candidate, y: packageId))
            );
    }

    public static bool IsTestProject(in this ProjectContext project, ILogger logger)
    {
        return project.ReferencesAnyOfPackages(packages: PackagesForTestProjectDetection, logger: logger);
    }

    /// <summary>
    ///     Determines whether the project explicitly opts out of being a test project by setting
    ///     <c>&lt;IsTestProject&gt;false&lt;/IsTestProject&gt;</c>. This is used to distinguish test
    ///     support libraries (e.g. <c>*.Mocks</c>, <c>*.Tests.Common</c>) that reference test packages
    ///     but are not themselves test-runner projects.
    /// </summary>
    public static bool IsExplicitlyNotTestProject(in this ProjectContext project)
    {
        string? isTestProject = project.GetProperty("IsTestProject");

        return isTestProject is not null && StringComparer.OrdinalIgnoreCase.Equals(x: isTestProject, y: "false");
    }

    public static void CheckNode(in ProjectContext project, string nodePresence, ILogger logger)
    {
        bool hasGlobalSetting = false;
        XmlNodeList? nodes = project.CsProjXml.SelectNodes("/Project/PropertyGroup[not(@Condition)]/" + nodePresence);

        if (nodes is not null)
        {
            hasGlobalSetting = nodes.OfType<XmlElement>().Any(ElementConfiguration.HasNoParentCondition);
        }

        IReadOnlyList<XmlElement> configurationGroups = ProjectDataCache
            .Get(project.CsProjXml)
            .ConditionalPropertyGroups;

        foreach (XmlElement propertyGroup in configurationGroups)
        {
            XmlNode? node = propertyGroup.SelectSingleNode(nodePresence);

            if (node is not null)
            {
                continue;
            }

            if (hasGlobalSetting)
            {
                continue;
            }

            string configuration = propertyGroup.GetAttribute(name: "Condition");
            logger.ConfigurationShouldSpecifyNodePrescence(
                projectName: project.Name,
                configuration: configuration,
                nodePresence: nodePresence
            );
        }

        if (!hasGlobalSetting && configurationGroups.Count == 0)
        {
            logger.ProjectShouldSpecifyNodePrescence(projectName: project.Name, nodePresence: nodePresence);
        }
    }

    public static void CheckValue(in ProjectContext project, string nodePresence, bool requiredValue, ILogger logger)
    {
        CheckValueCommon(
            project: project,
            nodePresence: nodePresence,
            isRequiredValue: v => IsRequiredValue(requiredValue: requiredValue, value: v),
            requiredValue.ToString(CultureInfo.InvariantCulture),
            logger: logger
        );
    }

    public static void CheckValue(in ProjectContext project, string nodePresence, string requiredValue, ILogger logger)
    {
        CheckValueCommon(
            project: project,
            nodePresence: nodePresence,
            isRequiredValue: v => IsRequiredValue(requiredValue: requiredValue, value: v),
            requiredValueDisplayText: requiredValue,
            logger: logger
        );
    }

    public static void CheckValue(
        in ProjectContext project,
        string nodePresence,
        Func<string, bool> isRequiredValue,
        string msg,
        ILogger logger
    )
    {
        CheckValueCommon(
            project: project,
            nodePresence: nodePresence,
            isRequiredValue: isRequiredValue,
            requiredValueDisplayText: msg,
            logger: logger
        );
    }

    private static void CheckValueCommon(
        in ProjectContext project,
        string nodePresence,
        Func<string, bool> isRequiredValue,
        string requiredValueDisplayText,
        ILogger logger
    )
    {
        bool hasGlobalSetting = CheckGlobalSettings(
            project: project,
            nodePresence: nodePresence,
            isRequiredValue: isRequiredValue
        );

        IReadOnlyList<XmlElement> configurationGroups = ProjectDataCache
            .Get(project.CsProjXml)
            .ConditionalPropertyGroups;

        if (configurationGroups.Count > 0)
        {
            CheckConditionalSettings(
                projectName: project.Name,
                nodePresence: nodePresence,
                isRequiredValue: isRequiredValue,
                requiredValueDisplayText: requiredValueDisplayText,
                configurationGroups: configurationGroups,
                hasGlobalSetting: hasGlobalSetting,
                logger: logger
            );
        }

        if (!hasGlobalSetting && configurationGroups.Count == 0)
        {
            logger.ProjectShouldSpecifyNodePrescenceAsValue(
                projectName: project.Name,
                nodePresence: nodePresence,
                requiredValueDisplayText: requiredValueDisplayText
            );
        }
    }

    private static void CheckConditionalSettings(
        string projectName,
        string nodePresence,
        Func<string, bool> isRequiredValue,
        string requiredValueDisplayText,
        IReadOnlyList<XmlElement> configurationGroups,
        bool hasGlobalSetting,
        ILogger logger
    )
    {
        foreach (XmlElement propertyGroup in configurationGroups)
        {
            XmlNode? node = propertyGroup.SelectSingleNode(nodePresence);

            Check(node: node, propertyGroup: propertyGroup);
        }

        void Check(XmlNode? node, XmlElement propertyGroup)
        {
            if (node is null)
            {
                if (hasGlobalSetting)
                {
                    return;
                }

                logger.ConfigurationShouldSpecifyNodePrescence(
                    projectName: projectName,
                    propertyGroup.GetAttribute(name: "Condition"),
                    nodePresence: nodePresence
                );

                return;
            }

            string value = GetTextValue(node);

            if (isRequiredValue(value) || hasGlobalSetting)
            {
                return;
            }

            logger.ConfigurationShouldSpecifyNodePrescenceAsValue(
                projectName: projectName,
                propertyGroup.GetAttribute(name: "Condition"),
                nodePresence: nodePresence,
                requiredValueDisplayText: requiredValueDisplayText
            );
        }
    }

    private static bool CheckGlobalSettings(
        in ProjectContext project,
        string nodePresence,
        Func<string, bool> isRequiredValue
    )
    {
        XmlNodeList? nodes = project.CsProjXml.SelectNodes("/Project/PropertyGroup[not(@Condition)]/" + nodePresence);

        return nodes is not null
            && nodes
                .OfType<XmlElement>()
                .Where(ElementConfiguration.HasNoParentCondition)
                .Select(GetTextValue)
                .Any(isRequiredValue);
    }

    private static string GetTextValue(XmlNode node)
    {
        return node.InnerText;
    }

    private static bool IsRequiredValue(bool requiredValue, string value)
    {
        return IsRequiredValue(requiredValue.ToString(CultureInfo.InvariantCulture), value: value);
    }

    private static bool IsRequiredValue(string requiredValue, string value)
    {
        return !string.IsNullOrWhiteSpace(value) && StringComparer.OrdinalIgnoreCase.Equals(x: value, y: requiredValue);
    }

    public static string GetOutputType(in this ProjectContext project)
    {
        const string defaultType = "Library";

        return project.GetStringProperty(path: "/Project/PropertyGroup/OutputType", defaultType: defaultType);
    }

    public static string GetStringProperty(this in ProjectContext project, string path, string defaultType)
    {
        XmlNode? outputTypeNode = project.CsProjXml.SelectSingleNode(path);

        if (outputTypeNode is not null)
        {
            return string.IsNullOrWhiteSpace(outputTypeNode.InnerText) ? defaultType : outputTypeNode.InnerText;
        }

        return defaultType;
    }

    public static string GetRuntimeIdentifiers(in this ProjectContext project)
    {
        const string defaultType = "";

        return project.GetStringProperty(path: "/Project/PropertyGroup/RuntimeIdentifiers", defaultType: defaultType);
    }

    public static bool IsPackable(in this ProjectContext project)
    {
        string value = project.GetStringProperty(path: "/Project/PropertyGroup/IsPackable", defaultType: "true");

        return StringComparer.OrdinalIgnoreCase.Equals(x: value, y: "true");
    }

    public static bool IsPublishable(in this ProjectContext project)
    {
        string value = project.GetStringProperty(path: "/Project/PropertyGroup/IsPublishable", defaultType: "true");

        return StringComparer.OrdinalIgnoreCase.Equals(x: value, y: "true");
    }

    public static bool IsAnalyzerOrSourceGenerator(in this ProjectContext project)
    {
        return project.IsAnalyzer() || project.IsSourceGenerator();
    }

    private static bool IsAnalyzer(in this ProjectContext project)
    {
        return project.HasProjectImport("$(SolutionDir)Analyzer.props");
    }

    private static bool IsSourceGenerator(in this ProjectContext project)
    {
        return project.HasProjectImport("$(SolutionDir)SourceGenerator.props");
    }

    public static bool HasProjectImport(in this ProjectContext project, string projectImport)
    {
        return ProjectDataCache
            .Get(project.CsProjXml)
            .ImportNodes.Select(import => import.GetAttribute(name: "Project"))
            .Any(candidate => StringComparer.OrdinalIgnoreCase.Equals(x: candidate, y: projectImport));
    }

    public static string? GetAwsProjectType(in this ProjectContext project)
    {
        return project.GetProperty("AWSProjectType");
    }

    public static string? GetProperty(in this ProjectContext project, string property)
    {
        XmlNode? outputTypeNode = project.CsProjXml.SelectSingleNode("/Project/PropertyGroup/" + property);

        if (outputTypeNode is not null)
        {
            if (!string.IsNullOrWhiteSpace(outputTypeNode.InnerText))
            {
                return outputTypeNode.InnerText;
            }
        }

        return null;
    }

    public static bool HasProperty(in this ProjectContext project, string property)
    {
        string? value = project.GetProperty(property);

        return !string.IsNullOrWhiteSpace(value);
    }

    public static bool IsPropertyDefined(in this ProjectContext project, string property)
    {
        return project.CsProjXml.SelectSingleNode("/Project/PropertyGroup/" + property) is not null;
    }

    public static bool IsFunFairTestProject(in this ProjectContext project)
    {
        XmlNode? outputTypeNode = project.CsProjXml.SelectSingleNode("/Project/PropertyGroup/FFTestProject");

        if (outputTypeNode is not null)
        {
            return !string.IsNullOrWhiteSpace(outputTypeNode.InnerText)
                && StringComparer.OrdinalIgnoreCase.Equals(x: outputTypeNode.InnerText, y: "true");
        }

        return false;
    }

    /// <summary>
    ///     Determines whether a NuGet <c>PrivateAssets</c> value grants "all" private assets,
    ///     treating it as an order-independent, case-insensitive semicolon-separated set rather
    ///     than requiring an exact match against the literal string "All".
    /// </summary>
    /// <param name="privateAssets">The raw <c>PrivateAssets</c> attribute or element value.</param>
    public static bool HasPrivateAssetsAll(string? privateAssets)
    {
        return !string.IsNullOrEmpty(privateAssets) && ToAssetSet(privateAssets).Contains("all");
    }

    /// <summary>
    ///     Determines whether a NuGet <c>ExcludeAssets</c> value excludes the <c>runtime</c> asset,
    ///     treating it as an order-independent, case-insensitive semicolon-separated set. An
    ///     <c>ExcludeAssets</c> value of "all" excludes everything, including runtime.
    /// </summary>
    /// <param name="excludeAssets">The raw <c>ExcludeAssets</c> attribute or element value.</param>
    public static bool ExcludesRuntimeAssets(string? excludeAssets)
    {
        if (string.IsNullOrEmpty(excludeAssets))
        {
            return false;
        }

        IReadOnlySet<string> assets = ToAssetSet(excludeAssets);

        return assets.Contains("runtime") || assets.Contains("all");
    }

    /// <summary>
    ///     Splits a semicolon-separated NuGet asset list (e.g. an <c>IncludeAssets</c>,
    ///     <c>ExcludeAssets</c> or <c>PrivateAssets</c> value) into an order-independent,
    ///     case-insensitive set of tokens.
    /// </summary>
    /// <param name="value">The raw semicolon-separated attribute or element value.</param>
    public static HashSet<string> ToAssetSet(string value)
    {
        return new HashSet<string>(SplitList(value), comparer: StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    ///     Splits a semicolon-separated MSBuild list (e.g. <c>Features</c> or <c>TargetFrameworks</c>) into its
    ///     trimmed, non-empty entries, preserving order and duplicates.
    /// </summary>
    /// <param name="value">The raw semicolon-separated element value.</param>
    public static string[] SplitList(string value)
    {
        return value.Split(
            separator: ';',
            options: StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
        );
    }
}
