using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;

internal static partial class MustNotDisableAnalyzersLoggingExtensions
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: {propertyName} must not be false, it disables analyzers."
    )]
    public static partial void AnalyzerPropertyDisabled(
        this ILogger<MustNotDisableAnalyzers> logger,
        string projectName,
        string fileName,
        string propertyName
    );

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: {itemName} item '{include}' loads an additional analyzer configuration."
    )]
    public static partial void AnalyzerConfigFileItemAdded(
        this ILogger<MustNotDisableAnalyzers> logger,
        string projectName,
        string fileName,
        string itemName,
        string include
    );

    [LoggerMessage(
        EventId = 3,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: Analyzer item '{remove}' must not be removed."
    )]
    public static partial void AnalyzerRemoved(
        this ILogger<MustNotDisableAnalyzers> logger,
        string projectName,
        string fileName,
        string remove
    );

    [LoggerMessage(
        EventId = 4,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: WarningLevel {warningLevel} is below the minimum of {minimum}."
    )]
    public static partial void WarningLevelLowered(
        this ILogger<MustNotDisableAnalyzers> logger,
        string projectName,
        string fileName,
        string warningLevel,
        int minimum
    );

    [LoggerMessage(
        EventId = 5,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: {propertyName} value '{value}' downgrades analysis."
    )]
    public static partial void AnalysisSettingDowngraded(
        this ILogger<MustNotDisableAnalyzers> logger,
        string projectName,
        string fileName,
        string propertyName,
        string value
    );
}
