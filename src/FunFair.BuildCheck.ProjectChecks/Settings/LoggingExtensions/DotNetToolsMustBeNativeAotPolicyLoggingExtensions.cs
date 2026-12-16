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

    [LoggerMessage(
        EventId = 5,
        Level = LogLevel.Error,
        Message = "{projectName}: DotNet tools must set ToolPackageRuntimeIdentifiers to exactly {requiredValue} so the tool packages follow RuntimeIdentifiers."
    )]
    public static partial void MustSetToolPackageRuntimeIdentifiersFromRuntimeIdentifiers(
        this ILogger<DotNetToolsMustBeNativeAotPolicy> logger,
        string projectName,
        string requiredValue
    );

    [LoggerMessage(
        EventId = 6,
        Level = LogLevel.Error,
        Message = "{projectName}: DotNet tools must include {anyRuntimeIdentifier} in RuntimeIdentifiers so a framework-dependent fallback package is produced."
    )]
    public static partial void RuntimeIdentifiersMustIncludeAny(
        this ILogger<DotNetToolsMustBeNativeAotPolicy> logger,
        string projectName,
        string anyRuntimeIdentifier
    );

    [LoggerMessage(
        EventId = 7,
        Level = LogLevel.Error,
        Message = "{projectName}: DotNet tools with PublishAot set to true must list at least one platform runtime identifier other than {anyRuntimeIdentifier} in RuntimeIdentifiers."
    )]
    public static partial void NativeAotToolMustListPlatformRuntimeIdentifier(
        this ILogger<DotNetToolsMustBeNativeAotPolicy> logger,
        string projectName,
        string anyRuntimeIdentifier
    );
}
