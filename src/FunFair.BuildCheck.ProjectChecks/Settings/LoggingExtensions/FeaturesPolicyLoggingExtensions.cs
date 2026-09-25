using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;

internal static partial class FeaturesPolicyLoggingExtensions
{
    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Error,
        Message = "{projectName}: Should specify Features including strict and flow-analysis"
    )]
    public static partial void FeaturesNotSpecified(this ILogger<FeaturesPolicy> logger, string projectName);

    [LoggerMessage(
        EventId = 2,
        Level = LogLevel.Error,
        Message = "{projectName}: Configuration {configuration} should specify Features including strict and flow-analysis"
    )]
    public static partial void ConfigurationDoesNotSpecifyFeatures(
        this ILogger<FeaturesPolicy> logger,
        string projectName,
        string configuration
    );

    [LoggerMessage(EventId = 3, Level = LogLevel.Error, Message = "{projectName}: Features must include {feature}")]
    public static partial void MissingRequiredFeature(
        this ILogger<FeaturesPolicy> logger,
        string projectName,
        string feature
    );

    [LoggerMessage(
        EventId = 4,
        Level = LogLevel.Error,
        Message = "{projectName}: Features contains unknown '{feature}'"
    )]
    public static partial void UnknownFeature(this ILogger<FeaturesPolicy> logger, string projectName, string feature);

    [LoggerMessage(
        EventId = 5,
        Level = LogLevel.Error,
        Message = "{projectName}: Features must not specify {feature} more than once"
    )]
    public static partial void DuplicateFeature(
        this ILogger<FeaturesPolicy> logger,
        string projectName,
        string feature
    );

    [LoggerMessage(
        EventId = 6,
        Level = LogLevel.Error,
        Message = "{projectName}: Features contains '{feature}' but runtime-async must be set to on or off"
    )]
    public static partial void InvalidRuntimeAsyncValue(
        this ILogger<FeaturesPolicy> logger,
        string projectName,
        string feature
    );

    [LoggerMessage(
        EventId = 7,
        Level = LogLevel.Error,
        Message = "{projectName}: Features contains '{feature}' but runtime-async requires net11.0 or later"
    )]
    public static partial void RuntimeAsyncRequiresNet11OrLater(
        this ILogger<FeaturesPolicy> logger,
        string projectName,
        string feature
    );
}
