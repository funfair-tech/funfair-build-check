using System;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings;

public sealed class NativeAotProjectsMustImportNativeAotProps : IProjectCheck
{
    private const string NATIVE_AOT_PROPS_IMPORT = "$(SolutionDir)NativeAot.props";

    private readonly ILogger<NativeAotProjectsMustImportNativeAotProps> _logger;
    private readonly string _solutionDirectory;

    public NativeAotProjectsMustImportNativeAotProps(
        IRepositorySettings repositorySettings,
        ILogger<NativeAotProjectsMustImportNativeAotProps> logger
    )
    {
        this._logger = logger;
        this._solutionDirectory = repositorySettings.SolutionDirectory;
    }

    public ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        if (!StringComparer.OrdinalIgnoreCase.Equals(x: project.GetProperty("PublishAot"), y: "true"))
        {
            return ValueTask.CompletedTask;
        }

        if (!project.HasProjectImport(NATIVE_AOT_PROPS_IMPORT))
        {
            this._logger.NativeAotProjectShouldImportNativeAotProps(
                projectName: project.Name,
                projectImport: NATIVE_AOT_PROPS_IMPORT
            );

            return ValueTask.CompletedTask;
        }

        if (
            project.IsImportFileMissing(
                projectImport: NATIVE_AOT_PROPS_IMPORT,
                solutionDirectory: this._solutionDirectory,
                out string importFile
            )
        )
        {
            this._logger.ImportedProjectFileDoesNotExist(
                projectName: project.Name,
                projectImport: NATIVE_AOT_PROPS_IMPORT,
                importFile: importFile
            );
        }

        return ValueTask.CompletedTask;
    }
}
