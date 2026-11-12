using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;

internal static partial class MustNotSuppressInSourceLoggingExtensions
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}: GlobalSuppressions.cs must not be used to suppress diagnostics."
    )]
    public static partial void GlobalSuppressionsFileFound(
        this ILogger<MustNotSuppressInSource> logger,
        string projectName,
        string fileName
    );

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}({line}): [{target}: SuppressMessage] must not be used to suppress diagnostics."
    )]
    public static partial void AssemblyOrModuleSuppressMessage(
        this ILogger<MustNotSuppressInSource> logger,
        string projectName,
        string fileName,
        int line,
        string target
    );
}
