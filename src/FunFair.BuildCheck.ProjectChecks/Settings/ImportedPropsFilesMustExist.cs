using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings;

public sealed class ImportedPropsFilesMustExist : IProjectCheck
{
    // Sorted alphabetically.
    private static readonly IReadOnlyList<string> DetectionImports =
    [
        "$(SolutionDir)Analyzer.props",
        "$(SolutionDir)NativeAot.props",
        "$(SolutionDir)SourceGenerator.props",
    ];

    private readonly ILogger<ImportedPropsFilesMustExist> _logger;
    private readonly string _solutionDirectory;

    public ImportedPropsFilesMustExist(
        IRepositorySettings repositorySettings,
        ILogger<ImportedPropsFilesMustExist> logger
    )
    {
        this._logger = logger;
        this._solutionDirectory = repositorySettings.SolutionDirectory;
    }

    public ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        foreach (string projectImport in DetectionImports)
        {
            this.CheckImport(project: project, projectImport: projectImport);
        }

        return ValueTask.CompletedTask;
    }

    private void CheckImport(in ProjectContext project, string projectImport)
    {
        if (!project.HasProjectImport(projectImport))
        {
            return;
        }

        if (
            project.IsImportFileMissing(
                projectImport: projectImport,
                solutionDirectory: this._solutionDirectory,
                out string importFile
            )
        )
        {
            this._logger.ImportedProjectFileDoesNotExist(
                projectName: project.Name,
                projectImport: projectImport,
                importFile: importFile
            );
        }
    }
}
