using System;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public abstract class ShouldUseAlternatePackage : IProjectCheck
{
    private readonly string _matchPackageId;
    private readonly string _usePackageId;
    private readonly ProjectType _projectType;

    protected ShouldUseAlternatePackage(
        string matchPackageId,
        string usePackageId,
        ProjectType projectType,
        ILogger logger
    )
    {
        this._matchPackageId = matchPackageId;
        this._usePackageId = usePackageId;
        this._projectType = projectType;
        this.Logger = logger;
    }

    protected ILogger Logger { get; }

    public ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        if (!this.CanCheck(project: project))
        {
            return ValueTask.CompletedTask;
        }

        string outputType = project.GetOutputType();
        ProjectType currentProjectType = StringComparer.OrdinalIgnoreCase.Equals(x: outputType, y: "Exe")
            ? ProjectType.EXE
            : ProjectType.LIBRARY;

        if (!this._projectType.HasFlag(currentProjectType))
        {
            // This check does not apply to this kind of project.
            return ValueTask.CompletedTask;
        }

        bool checkCoversExeShapedProjects = this._projectType.HasFlag(ProjectType.EXE);

        if (!checkCoversExeShapedProjects)
        {
            string? awsProjectType = project.GetAwsProjectType();

            if (awsProjectType is not null && StringComparer.OrdinalIgnoreCase.Equals(x: awsProjectType, y: "Lambda"))
            {
                // Lambdas are effectively executables so can use whatever they want,
                // unless this check has explicitly opted into covering Exe-shaped projects.
                return ValueTask.CompletedTask;
            }
        }

        if (this.ShouldExclude(project: project, logger: this.Logger))
        {
            // Test projects can use whatever they want.
            return ValueTask.CompletedTask;
        }

        if (project.ReferencesPackage(this._matchPackageId, this.Logger))
        {
            this.Logger.UseAlternatePackageIdForMatchedPackageId(
                projectName: project.Name,
                usePackageId: this._usePackageId,
                matchPackageId: this._matchPackageId
            );
        }

        return ValueTask.CompletedTask;
    }

    protected virtual bool CanCheck(in ProjectContext project)
    {
        return true;
    }

    protected virtual bool ShouldExclude(in ProjectContext project, ILogger logger)
    {
        return false;
    }
}
