using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;

internal static partial class MustNotDisableUnexpectedWarningsLoggingExtensions
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: Configuration {configuration} hides warning {warning}."
    )]
    public static partial void ConfigurationHidesWarning(
        this ILogger<MustNotDisableUnexpectedWarnings> logger,
        string projectName,
        string fileName,
        string configuration,
        string warning
    );

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: Global Configuration hides warning {warning}."
    )]
    public static partial void GlobalConfigurationHidesWarning(
        this ILogger<MustNotDisableUnexpectedWarnings> logger,
        string projectName,
        string fileName,
        string warning
    );

    [LoggerMessage(
        EventId = 3,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: WarningsNotAsErrors must not be defined in imported project files."
    )]
    public static partial void ImportedFileDefinesWarningsNotAsErrors(
        this ILogger<MustNotDisableUnexpectedWarnings> logger,
        string projectName,
        string fileName
    );
}
