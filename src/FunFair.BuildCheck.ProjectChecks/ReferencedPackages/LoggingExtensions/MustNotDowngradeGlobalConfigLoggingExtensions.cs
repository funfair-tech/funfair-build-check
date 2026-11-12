using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;

internal static partial class MustNotDowngradeGlobalConfigLoggingExtensions
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: {fileName}({line}): Rule {ruleId} must not be downgraded to {severity}."
    )]
    public static partial void GlobalConfigDowngradesRule(
        this ILogger<MustNotDowngradeGlobalConfig> logger,
        string projectName,
        string fileName,
        int line,
        string ruleId,
        string severity
    );
}
