using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings;

public sealed class ImportCommonProps : IProjectCheck
{
    private readonly ILogger<ImportCommonProps> _logger;
    private readonly string _projectImport;
    private readonly string _solutionDirectory;

    public ImportCommonProps(IRepositorySettings repositorySettings, ILogger<ImportCommonProps> logger)
    {
        this._logger = logger;

        this._projectImport = repositorySettings.ProjectImport;
        this._solutionDirectory = repositorySettings.SolutionDirectory;
    }

    public ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(this._projectImport))
        {
            return ValueTask.CompletedTask;
        }

        if (!project.IsPackable())
        {
            return ValueTask.CompletedTask;
        }

        if (!project.HasProjectImport(this._projectImport))
        {
            this._logger.PackableProjectShouldImportProject(
                projectName: project.Name,
                projectImport: this._projectImport
            );

            return ValueTask.CompletedTask;
        }

        if (
            project.IsImportFileMissing(
                projectImport: this._projectImport,
                solutionDirectory: this._solutionDirectory,
                out string importFile
            )
        )
        {
            this._logger.ImportedProjectFileDoesNotExist(
                projectName: project.Name,
                projectImport: this._projectImport,
                importFile: importFile
            );
        }

        return ValueTask.CompletedTask;
    }
}
