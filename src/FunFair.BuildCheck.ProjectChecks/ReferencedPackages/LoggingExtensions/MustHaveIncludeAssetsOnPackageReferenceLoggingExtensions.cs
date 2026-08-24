using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;

internal static partial class MustHaveIncludeAssetsOnPackageReferenceLoggingExtensions
{
    [LoggerMessage(
        EventId = 0,
        Level = LogLevel.Error,
        Message = "{projectName}: Package {packageId} is missing IncludeAssets (expected {expected})."
    )]
    public static partial void MissingIncludeAssets(
        this ILogger<MustHaveIncludeAssetsOnPackageReference> logger,
        string projectName,
        string packageId,
        string expected
    );

    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: Package {packageId} has IncludeAssets {actual} but expected {expected}."
    )]
    public static partial void IncludeAssetsDoesNotMatchExpectedValue(
        this ILogger<MustHaveIncludeAssetsOnPackageReference> logger,
        string projectName,
        string packageId,
        string expected,
        string actual
    );
}
