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

        if (HasRuntimeIdentifiers(project))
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
        string? value = project.GetProperty("CreateRidSpecificToolPackages");

        return value is not null && StringComparer.OrdinalIgnoreCase.Equals(x: value, y: "false");
    }

    private static bool HasRuntimeIdentifiers(in ProjectContext project)
    {
        bool hasRuntimeIdentifiers = Array.Exists(
            project.GetRuntimeIdentifiers().Split(";"),
            match: static item => !string.IsNullOrWhiteSpace(item)
        );

        return hasRuntimeIdentifiers || project.HasProperty("RuntimeIdentifier");
    }
}
