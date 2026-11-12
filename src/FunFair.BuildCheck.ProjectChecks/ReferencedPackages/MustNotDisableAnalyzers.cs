using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class MustNotDisableAnalyzers : IProjectCheck
{
    private const int MinimumWarningLevel = 5;

    private static readonly IReadOnlyList<string> MustNotBeFalseProperties =
    [
        "RunAnalyzers",
        "RunAnalyzersDuringBuild",
    ];

    private static readonly IReadOnlyList<string> DowngradedAnalysisModes =
    [
        "None",
        "Default",
        "Minimum",
        "Recommended",
    ];

    private readonly ILogger<MustNotDisableAnalyzers> _logger;
    private readonly IProjectXmlLoader _projectXmlLoader;

    public MustNotDisableAnalyzers(IProjectXmlLoader projectXmlLoader, ILogger<MustNotDisableAnalyzers> logger)
    {
        this._projectXmlLoader = projectXmlLoader;
        this._logger = logger;
    }

    public async ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        this.CheckFile(projectName: project.Name, fileName: project.Name + ".csproj", xml: project.CsProjXml);

        IReadOnlyList<ImportedProjectFile> importedFiles = await ImportedProjectFiles.LoadAsync(
            project: project,
            projectXmlLoader: this._projectXmlLoader,
            cancellationToken: cancellationToken
        );

        foreach (ImportedProjectFile importedFile in importedFiles)
        {
            this.CheckFile(projectName: project.Name, fileName: importedFile.Path, xml: importedFile.Xml);
        }
    }

    private void CheckFile(string projectName, string fileName, XmlDocument xml)
    {
        foreach (
            string property in MustNotBeFalseProperties.Where(property =>
                Elements(xml: xml, xpath: "/Project/PropertyGroup/" + property)
                    .Any(element => StringComparer.OrdinalIgnoreCase.Equals(x: element.InnerText.Trim(), y: "false"))
            )
        )
        {
            this._logger.AnalyzerPropertyDisabled(projectName: projectName, fileName: fileName, propertyName: property);
        }

        this.CheckAnalyzerConfigItems(projectName: projectName, fileName: fileName, xml: xml);
        this.CheckWarningLevel(projectName: projectName, fileName: fileName, xml: xml);
        this.CheckAnalysisDowngrades(projectName: projectName, fileName: fileName, xml: xml);
    }

    private void CheckAnalyzerConfigItems(string projectName, string fileName, XmlDocument xml)
    {
        foreach (string itemName in new[] { "GlobalAnalyzerConfigFiles", "EditorConfigFiles" })
        {
            foreach (XmlElement element in Elements(xml: xml, xpath: "//" + itemName + "[@Include]"))
            {
                this._logger.AnalyzerConfigFileItemAdded(
                    projectName: projectName,
                    fileName: fileName,
                    itemName: itemName,
                    include: element.GetAttribute(name: "Include")
                );
            }
        }

        foreach (XmlElement element in Elements(xml: xml, xpath: "//Analyzer[@Remove]"))
        {
            this._logger.AnalyzerRemoved(
                projectName: projectName,
                fileName: fileName,
                remove: element.GetAttribute(name: "Remove")
            );
        }
    }

    private void CheckWarningLevel(string projectName, string fileName, XmlDocument xml)
    {
        foreach (XmlElement element in Elements(xml: xml, xpath: "/Project/PropertyGroup/WarningLevel"))
        {
            string value = element.InnerText.Trim();

            if (
                int.TryParse(s: value, style: NumberStyles.None, provider: CultureInfo.InvariantCulture, out int level)
                && level < MinimumWarningLevel
            )
            {
                this._logger.WarningLevelLowered(
                    projectName: projectName,
                    fileName: fileName,
                    warningLevel: value,
                    minimum: MinimumWarningLevel
                );
            }
        }
    }

    private void CheckAnalysisDowngrades(string projectName, string fileName, XmlDocument xml)
    {
        this.CheckAnalysisDowngrade(
            projectName: projectName,
            fileName: fileName,
            xml: xml,
            propertyName: "AnalysisMode",
            isDowngraded: IsDowngradedAnalysisMode
        );
        this.CheckAnalysisDowngrade(
            projectName: projectName,
            fileName: fileName,
            xml: xml,
            propertyName: "AnalysisLevel",
            isDowngraded: IsDowngradedAnalysisLevel
        );
    }

    private void CheckAnalysisDowngrade(
        string projectName,
        string fileName,
        XmlDocument xml,
        string propertyName,
        Func<string, bool> isDowngraded
    )
    {
        foreach (XmlElement element in Elements(xml: xml, xpath: "/Project/PropertyGroup/" + propertyName))
        {
            string value = element.InnerText.Trim();

            if (isDowngraded(value))
            {
                this._logger.AnalysisSettingDowngraded(
                    projectName: projectName,
                    fileName: fileName,
                    propertyName: propertyName,
                    value: value
                );
            }
        }
    }

    private static bool IsDowngradedAnalysisMode(string value)
    {
        return DowngradedAnalysisModes.Contains(value: value, comparer: StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsDowngradedAnalysisLevel(string value)
    {
        return StringComparer.OrdinalIgnoreCase.Equals(x: value, y: "none")
            || value.EndsWith(value: "-none", comparisonType: StringComparison.OrdinalIgnoreCase)
            || value.EndsWith(value: "-minimum", comparisonType: StringComparison.OrdinalIgnoreCase)
            || value.EndsWith(value: "-default", comparisonType: StringComparison.OrdinalIgnoreCase)
            || value.EndsWith(value: "-recommended", comparisonType: StringComparison.OrdinalIgnoreCase);
    }

    private static IEnumerable<XmlElement> Elements(XmlDocument xml, string xpath)
    {
        XmlNodeList? nodes = xml.SelectNodes(xpath);

        return nodes is null ? [] : nodes.OfType<XmlElement>();
    }
}
