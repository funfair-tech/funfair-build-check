using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;

internal static partial class DotNetToolsMustBeNativeAotPolicyLoggingExtensions
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: DotNet tools must set {propertyName} to {requiredValue} so they ship as native AOT, trimmed binaries."
    )]
    public static partial void MustSetProperty(
        this ILogger<DotNetToolsMustBeNativeAotPolicy> logger,
        string projectName,
        string propertyName,
        string requiredValue
    );

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Error,
        Message = "{projectName}: DotNet tools must not set IsTrimmable to false."
    )]
    public static partial void MustNotDisableIsTrimmable(
        this ILogger<DotNetToolsMustBeNativeAotPolicy> logger,
        string projectName
    );

    [LoggerMessage(
        EventId = 3,
        Level = LogLevel.Error,
        Message = "{projectName}: DotNet tools must set ToolPackageRuntimeIdentifiers or RuntimeIdentifiers to a non-empty list of runtime identifiers so per-RID native packages are produced."
    )]
    public static partial void MustSpecifyToolPackageRuntimeIdentifiers(
        this ILogger<DotNetToolsMustBeNativeAotPolicy> logger,
        string projectName
    );

    [LoggerMessage(
        EventId = 4,
        Level = LogLevel.Error,
        Message = "{projectName}: {optOutProperty} is set to true but {reasonProperty} is missing or empty; the opt-out from native AOT requires a reason."
    )]
    public static partial void OptOutMustSpecifyReason(
        this ILogger<DotNetToolsMustBeNativeAotPolicy> logger,
        string projectName,
        string optOutProperty,
        string reasonProperty
    );
}
