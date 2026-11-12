using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class MustNotDisableUnexpectedWarnings : IProjectCheck
{
    private static readonly IReadOnlyList<string> AllowedWarnings =
    [
        // Xml Docs
        "1591",
    ];

    private static readonly IReadOnlyList<string> AllowedTestProjectWarnings = [];

    private readonly ILogger<MustNotDisableUnexpectedWarnings> _logger;
    private readonly IProjectXmlLoader _projectXmlLoader;

    public MustNotDisableUnexpectedWarnings(
        IProjectXmlLoader projectXmlLoader,
        ILogger<MustNotDisableUnexpectedWarnings> logger
    )
    {
        this._projectXmlLoader = projectXmlLoader;
        this._logger = logger;
    }

    public async ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        bool isTestProject = project.IsTestProject(logger: this._logger);

        IReadOnlyList<string> allowedWarnings = isTestProject ? AllowedTestProjectWarnings : AllowedWarnings;

        this.CheckFile(
            projectName: project.Name,
            fileName: project.Name + ".csproj",
            xml: project.CsProjXml,
            allowedWarnings: allowedWarnings,
            isImported: false
        );

        IReadOnlyList<ImportedProjectFile> importedFiles = await ImportedProjectFiles.LoadAsync(
            project: project,
            projectXmlLoader: this._projectXmlLoader,
            cancellationToken: cancellationToken
        );

        foreach (ImportedProjectFile importedFile in importedFiles)
        {
            this.CheckFile(
                projectName: project.Name,
                fileName: importedFile.Path,
                xml: importedFile.Xml,
                allowedWarnings: allowedWarnings,
                isImported: true
            );
        }
    }

    private void CheckFile(
        string projectName,
        string fileName,
        XmlDocument xml,
        IReadOnlyList<string> allowedWarnings,
        bool isImported
    )
    {
        const string nodePresence = "NoWarn";
        XmlNodeList? nodes = xml.SelectNodes("/Project/PropertyGroup[not(@Condition)]/" + nodePresence);

        if (nodes is not null)
        {
            this.CheckGlobalConfiguration(
                projectName: projectName,
                fileName: fileName,
                nodes: nodes,
                allowedWarnings: allowedWarnings
            );
        }

        XmlNodeList? configurationGroups = xml.SelectNodes(xpath: "/Project/PropertyGroup[@Condition]");

        if (configurationGroups is not null)
        {
            this.CheckConfigurationGroup(
                projectName: projectName,
                fileName: fileName,
                configurationGroups: configurationGroups,
                nodePresence: nodePresence,
                allowedWarnings: allowedWarnings
            );
        }

        // In the project file itself WarningsNotAsErrors is already covered by the property checks.
        if (isImported && xml.SelectSingleNode("/Project/PropertyGroup/WarningsNotAsErrors") is not null)
        {
            this._logger.ImportedFileDefinesWarningsNotAsErrors(projectName: projectName, fileName: fileName);
        }
    }

    private void CheckConfigurationGroup(
        string projectName,
        string fileName,
        XmlNodeList configurationGroups,
        string nodePresence,
        IReadOnlyList<string> allowedWarnings
    )
    {
        foreach (XmlElement propertyGroup in configurationGroups.OfType<XmlElement>())
        {
            XmlNode? node = propertyGroup.SelectSingleNode(nodePresence);

            if (node is null)
            {
                continue;
            }

            string value = GetTextValue(node);

            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            string configuration = propertyGroup.GetAttribute(name: "Condition");

            IReadOnlyList<string> warnings = ExtractWarnings(value);

            foreach (
                string warning in warnings.Where(warning =>
                    !ReferencesGlobalWarning(warning)
                    && !allowedWarnings.Contains(value: warning, comparer: StringComparer.OrdinalIgnoreCase)
                )
            )
            {
                this._logger.ConfigurationHidesWarning(
                    projectName: projectName,
                    fileName: fileName,
                    configuration: configuration,
                    warning: warning
                );
            }
        }
    }

    private static bool ReferencesGlobalWarning(string warning)
    {
        return StringComparer.Ordinal.Equals(x: warning, y: "$(NoWarn)");
    }

    private void CheckGlobalConfiguration(
        string projectName,
        string fileName,
        XmlNodeList nodes,
        IReadOnlyList<string> allowedWarnings
    )
    {
        foreach (XmlElement item in nodes.OfType<XmlElement>().Where(ElementConfiguration.HasNoParentCondition))
        {
            string value = GetTextValue(item);

            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            IReadOnlyList<string> warnings = ExtractWarnings(value);

            foreach (
                string warning in warnings.Where(warning =>
                    !allowedWarnings.Contains(value: warning, comparer: StringComparer.OrdinalIgnoreCase)
                )
            )
            {
                this._logger.GlobalConfigurationHidesWarning(
                    projectName: projectName,
                    fileName: fileName,
                    warning: warning
                );
            }
        }
    }

    private static IReadOnlyList<string> ExtractWarnings(string value)
    {
        return
        [
            .. value
                .Split(separator: ';')
                .Where(predicate: HasContent)
                .SelectMany(selector: static s => s.Split(separator: ',').Where(predicate: HasContent))
                .Where(predicate: static s => !string.IsNullOrWhiteSpace(s))
                .Order(StringComparer.OrdinalIgnoreCase),
        ];
    }

    private static bool HasContent(string t)
    {
        return !string.IsNullOrWhiteSpace(t);
    }

    private static string GetTextValue(XmlNode node)
    {
        return node.InnerText;
    }
}
