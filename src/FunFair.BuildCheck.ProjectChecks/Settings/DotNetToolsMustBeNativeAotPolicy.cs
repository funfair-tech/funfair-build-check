using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings;

public sealed class DotNetToolsMustBeNativeAotPolicy : IProjectCheck
{
    private const string ALLOW_NON_AOT_TOOL = "BuildCheckAllowNonAotTool";
    private const string ALLOW_NON_AOT_TOOL_REASON = "BuildCheckAllowNonAotToolReason";

    private static readonly IReadOnlyList<RequiredProperty> RequiredProperties =
    [
        new(Name: "PublishAot", Value: "true"),
        new(Name: "IsAotCompatible", Value: "true"),
        new(Name: "EnableTrimAnalyzer", Value: "true"),
        new(Name: "EnableAotAnalyzer", Value: "true"),
        new(Name: "PublishTrimmed", Value: "true"),
        new(Name: "TrimMode", Value: "full"),
    ];

    private readonly ILogger<DotNetToolsMustBeNativeAotPolicy> _logger;

    public DotNetToolsMustBeNativeAotPolicy(ILogger<DotNetToolsMustBeNativeAotPolicy> logger)
    {
        this._logger = logger;
    }

    public ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        if (!project.IsDotNetTool())
        {
            return ValueTask.CompletedTask;
        }

        if (IsOptOutRequested(project))
        {
            if (project.HasProperty(ALLOW_NON_AOT_TOOL_REASON))
            {
                return ValueTask.CompletedTask;
            }

            this._logger.OptOutMustSpecifyReason(
                projectName: project.Name,
                optOutProperty: ALLOW_NON_AOT_TOOL,
                reasonProperty: ALLOW_NON_AOT_TOOL_REASON
            );
        }

        this.CheckRequiredProperties(project);
        this.CheckIsTrimmable(project);
        this.CheckRuntimeIdentifiers(project);

        return ValueTask.CompletedTask;
    }

    private static bool IsOptOutRequested(in ProjectContext project)
    {
        return StringComparer.OrdinalIgnoreCase.Equals(x: project.GetProperty(ALLOW_NON_AOT_TOOL), y: "true");
    }

    private void CheckRequiredProperties(in ProjectContext project)
    {
        foreach (RequiredProperty requiredProperty in RequiredProperties)
        {
            string? value = project.GetProperty(requiredProperty.Name);

            if (!StringComparer.OrdinalIgnoreCase.Equals(x: value, y: requiredProperty.Value))
            {
                this._logger.MustSetProperty(
                    projectName: project.Name,
                    propertyName: requiredProperty.Name,
                    requiredValue: requiredProperty.Value
                );
            }
        }
    }

    private void CheckIsTrimmable(in ProjectContext project)
    {
        if (StringComparer.OrdinalIgnoreCase.Equals(x: project.GetProperty("IsTrimmable"), y: "false"))
        {
            this._logger.MustNotDisableIsTrimmable(project.Name);
        }
    }

    // Matches the SDK's own _UserSpecifiedToolPackageRids computation in
    // Microsoft.NET.PackTool.targets: only ToolPackageRuntimeIdentifiers, falling back to
    // RuntimeIdentifiers, produces per-RID native tool packages; the singular RuntimeIdentifier does not.
    private void CheckRuntimeIdentifiers(in ProjectContext project)
    {
        if (!project.HasProperty("ToolPackageRuntimeIdentifiers") && !project.HasProperty("RuntimeIdentifiers"))
        {
            this._logger.MustSpecifyToolPackageRuntimeIdentifiers(project.Name);
        }
    }

    [DebuggerDisplay("{Name,nq}={Value,nq}")]
    private readonly record struct RequiredProperty(string Name, string Value);
}
