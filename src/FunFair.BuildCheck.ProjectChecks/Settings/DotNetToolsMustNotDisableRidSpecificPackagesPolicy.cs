using System;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings;

public sealed class DotNetToolsMustNotDisableRidSpecificPackagesPolicy : IProjectCheck
{
    private readonly ILogger<DotNetToolsMustNotDisableRidSpecificPackagesPolicy> _logger;

    public DotNetToolsMustNotDisableRidSpecificPackagesPolicy(
        ILogger<DotNetToolsMustNotDisableRidSpecificPackagesPolicy> logger
    )
    {
        this._logger = logger;
    }

    public ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        if (!IsToolProject(project))
        {
            return ValueTask.CompletedTask;
        }

        if (!IsRidSpecificToolPackagesDisabled(project))
        {
            return ValueTask.CompletedTask;
        }

        if (HasToolPackageRuntimeIdentifiers(project))
        {
            this._logger.MustNotDisableRidSpecificPackages(project.Name);
        }

        return ValueTask.CompletedTask;
    }

    private static bool IsToolProject(in ProjectContext project)
    {
        return project.IsDotNetTool()
            || StringComparer.OrdinalIgnoreCase.Equals(x: project.GetProperty("IsTool"), y: "true")
            || project.HasProperty("ToolCommandName");
    }

    private static bool IsRidSpecificToolPackagesDisabled(in ProjectContext project)
    {
        return StringComparer.OrdinalIgnoreCase.Equals(
            x: project.GetProperty("CreateRidSpecificToolPackages"),
            y: "false"
        );
    }

    // Matches the SDK's own _UserSpecifiedToolPackageRids computation in
    // Microsoft.NET.PackTool.targets: ToolPackageRuntimeIdentifiers, falling back to
    // RuntimeIdentifiers, is what determines whether RID-specific tool packages are produced.
    // The singular RuntimeIdentifier is not part of that computation, so it is deliberately
    // not checked here.
    private static bool HasToolPackageRuntimeIdentifiers(in ProjectContext project)
    {
        return project.HasProperty("ToolPackageRuntimeIdentifiers") || project.HasProperty("RuntimeIdentifiers");
    }
}
