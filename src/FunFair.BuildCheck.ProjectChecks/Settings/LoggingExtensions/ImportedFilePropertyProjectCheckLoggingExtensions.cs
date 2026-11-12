using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;

internal static partial class ImportedFilePropertyProjectCheckLoggingExtensions
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: {propertyName} is '{value}', it should be '{requiredValue}'."
    )]
    public static partial void ImportedFileOverridesProperty(
        this ILogger<ImportedFilePropertyProjectCheck> logger,
        string projectName,
        string fileName,
        string propertyName,
        string value,
        string requiredValue
    );

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: {propertyName} must not be defined."
    )]
    public static partial void ImportedFileDefinesProperty(
        this ILogger<ImportedFilePropertyProjectCheck> logger,
        string projectName,
        string fileName,
        string propertyName
    );
}
