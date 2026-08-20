using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;

internal static partial class DotNetToolsMustNotDisableRidSpecificPackagesPolicyLoggingExtensions
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: DotNet tools targeting RuntimeIdentifiers must not set CreateRidSpecificToolPackages to false, as this silently stops the RID-specific tool packages being produced."
    )]
    public static partial void MustNotDisableRidSpecificPackages(
        this ILogger<DotNetToolsMustNotDisableRidSpecificPackagesPolicy> logger,
        string projectName
    );
}
