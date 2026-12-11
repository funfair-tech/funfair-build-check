using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;

internal static partial class ImportedPropsFilesMustExistLoggingExtensions
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: <Import Project=\"{projectImport}\" /> refers to {importFile} which does not exist"
    )]
    public static partial void ImportedProjectFileDoesNotExist(
        this ILogger<ImportedPropsFilesMustExist> logger,
        string projectName,
        string projectImport,
        string importFile
    );
}
