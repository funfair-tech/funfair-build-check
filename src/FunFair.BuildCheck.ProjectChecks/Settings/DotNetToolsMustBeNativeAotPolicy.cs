using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
    private const string ANY_RUNTIME_IDENTIFIER = "any";
    private const string TOOL_PACKAGE_RUNTIME_IDENTIFIERS = "ToolPackageRuntimeIdentifiers";
    private const string TOOL_PACKAGE_RUNTIME_IDENTIFIERS_VALUE = "$(RuntimeIdentifiers)";

    // Sort order: report order (AOT publishing and compatibility, then analyzers, then trimming)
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

        this.CheckToolPackageRuntimeIdentifiers(project);
        this.CheckRuntimeIdentifiers(project);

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

    private void CheckToolPackageRuntimeIdentifiers(in ProjectContext project)
    {
        string? value = project.GetProperty(TOOL_PACKAGE_RUNTIME_IDENTIFIERS);

        if (!StringComparer.OrdinalIgnoreCase.Equals(x: value?.Trim(), y: TOOL_PACKAGE_RUNTIME_IDENTIFIERS_VALUE))
        {
            this._logger.MustSetToolPackageRuntimeIdentifiersFromRuntimeIdentifiers(
                projectName: project.Name,
                requiredValue: TOOL_PACKAGE_RUNTIME_IDENTIFIERS_VALUE
            );
        }
    }

    // The any RID makes the SDK produce a framework-dependent fallback package for platforms that have no
    // native package; a native AOT tool also needs at least one platform RID or no native package is produced.
    private void CheckRuntimeIdentifiers(in ProjectContext project)
    {
        IReadOnlyList<string> runtimeIdentifiers = GetRuntimeIdentifiers(project);

        if (!runtimeIdentifiers.Contains(value: ANY_RUNTIME_IDENTIFIER, comparer: StringComparer.OrdinalIgnoreCase))
        {
            this._logger.RuntimeIdentifiersMustIncludeAny(
                projectName: project.Name,
                anyRuntimeIdentifier: ANY_RUNTIME_IDENTIFIER
            );
        }

        if (
            IsPublishAot(project)
            && runtimeIdentifiers.All(rid => StringComparer.OrdinalIgnoreCase.Equals(x: rid, y: ANY_RUNTIME_IDENTIFIER))
        )
        {
            this._logger.NativeAotToolMustListPlatformRuntimeIdentifier(
                projectName: project.Name,
                anyRuntimeIdentifier: ANY_RUNTIME_IDENTIFIER
            );
        }
    }

    private static IReadOnlyList<string> GetRuntimeIdentifiers(in ProjectContext project)
    {
        string? value = project.GetProperty("RuntimeIdentifiers");

        if (value is null)
        {
            return [];
        }

        return value.Split(
            separator: ';',
            options: StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries
        );
    }

    private static bool IsPublishAot(in ProjectContext project)
    {
        return StringComparer.OrdinalIgnoreCase.Equals(x: project.GetProperty("PublishAot"), y: "true");
    }

    [DebuggerDisplay("{Name,nq}={Value,nq}")]
    private readonly record struct RequiredProperty(string Name, string Value);
}
