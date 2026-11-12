using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings;

public sealed class ImportedFilePropertyProjectCheck : IProjectCheck
{
    private readonly Func<ProjectContext, bool>? _canCheck;
    private readonly ILogger<ImportedFilePropertyProjectCheck> _logger;
    private readonly string _propertyName;
    private readonly IProjectXmlLoader _projectXmlLoader;
    private readonly string? _requiredValue;

    public ImportedFilePropertyProjectCheck(
        string propertyName,
        string? requiredValue,
        Func<ProjectContext, bool>? canCheck,
        IProjectXmlLoader projectXmlLoader,
        ILogger<ImportedFilePropertyProjectCheck> logger
    )
    {
        this._propertyName = propertyName;
        this._requiredValue = requiredValue;
        this._canCheck = canCheck;
        this._projectXmlLoader = projectXmlLoader;
        this._logger = logger;
    }

    public async ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        if (this._canCheck is not null && !this._canCheck(project))
        {
            return;
        }

        IReadOnlyList<ImportedProjectFile> importedFiles = await ImportedProjectFiles.LoadAsync(
            project: project,
            projectXmlLoader: this._projectXmlLoader,
            cancellationToken: cancellationToken
        );

        foreach (ImportedProjectFile importedFile in importedFiles)
        {
            this.CheckFile(project: project, importedFile: importedFile);
        }
    }

    private void CheckFile(in ProjectContext project, ImportedProjectFile importedFile)
    {
        XmlNodeList? nodes = importedFile.Xml.SelectNodes("/Project/PropertyGroup/" + this._propertyName);

        if (nodes is null)
        {
            return;
        }

        foreach (XmlElement node in nodes.OfType<XmlElement>())
        {
            string value = node.InnerText.Trim();

            if (this._requiredValue is null)
            {
                this._logger.ImportedFileDefinesProperty(
                    projectName: project.Name,
                    fileName: importedFile.Path,
                    propertyName: this._propertyName
                );
            }
            else if (!StringComparer.OrdinalIgnoreCase.Equals(x: value, y: this._requiredValue))
            {
                this._logger.ImportedFileOverridesProperty(
                    projectName: project.Name,
                    fileName: importedFile.Path,
                    propertyName: this._propertyName,
                    value: value,
                    requiredValue: this._requiredValue
                );
            }
        }
    }
}
