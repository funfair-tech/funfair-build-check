using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings;

public sealed class TestProjectsMustImportUnitTestsProps : IProjectCheck
{
    private const string UNIT_TESTS_PROPS_IMPORT = "$(SolutionDir)UnitTests.props";

    private readonly ILogger<TestProjectsMustImportUnitTestsProps> _logger;
    private readonly string _solutionDirectory;

    public TestProjectsMustImportUnitTestsProps(
        IRepositorySettings repositorySettings,
        ILogger<TestProjectsMustImportUnitTestsProps> logger
    )
    {
        this._logger = logger;
        this._solutionDirectory = repositorySettings.SolutionDirectory;
    }

    public ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        if (!project.IsTestProject(this._logger))
        {
            return ValueTask.CompletedTask;
        }

        if (project.IsExplicitlyNotTestProject())
        {
            return ValueTask.CompletedTask;
        }

        if (!project.HasProjectImport(UNIT_TESTS_PROPS_IMPORT))
        {
            this._logger.TestProjectShouldImportUnitTestsProps(
                projectName: project.Name,
                projectImport: UNIT_TESTS_PROPS_IMPORT
            );

            return ValueTask.CompletedTask;
        }

        if (
            project.IsImportFileMissing(
                projectImport: UNIT_TESTS_PROPS_IMPORT,
                solutionDirectory: this._solutionDirectory,
                out string importFile
            )
        )
        {
            this._logger.ImportedProjectFileDoesNotExist(
                projectName: project.Name,
                projectImport: UNIT_TESTS_PROPS_IMPORT,
                importFile: importFile
            );
        }

        return ValueTask.CompletedTask;
    }
}
