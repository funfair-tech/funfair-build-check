using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;

internal static partial class NativeAotProjectsMustImportNativeAotPropsLoggingExtensions
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: Project with PublishAot set to true should <Import Project=\"{projectImport}\" Condition=\"Exists('{projectImport}')\" />"
    )]
    public static partial void NativeAotProjectShouldImportNativeAotProps(
        this ILogger<NativeAotProjectsMustImportNativeAotProps> logger,
        string projectName,
        string projectImport
    );

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Error,
        Message = "{projectName}: <Import Project=\"{projectImport}\" /> refers to {importFile} which does not exist"
    )]
    public static partial void ImportedProjectFileDoesNotExist(
        this ILogger<NativeAotProjectsMustImportNativeAotProps> logger,
        string projectName,
        string projectImport,
        string importFile
    );
}
