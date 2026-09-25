using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages;
using FunFair.BuildCheck.ProjectChecks.Settings.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.Settings;

public sealed class FeaturesPolicy : IProjectCheck
{
    private const string RUNTIME_ASYNC = "runtime-async";

    private static readonly IReadOnlyList<string> RequiredFeatures = ["strict", "flow-analysis"];

    private static readonly IReadOnlyList<string> RuntimeAsyncValues = ["on", "off"];

    private readonly ILogger<FeaturesPolicy> _logger;

    public FeaturesPolicy(ILogger<FeaturesPolicy> logger)
    {
        this._logger = logger;
    }

    public async ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        IReadOnlyList<XmlElement> features =
        [
            .. project.CsProjXml.SelectNodes("/Project/PropertyGroup/Features")?.OfType<XmlElement>() ?? [],
        ];

        this.CheckFeaturesAreSpecified(project: project, features: features);

        foreach (XmlElement element in features)
        {
            await this.CheckFeaturesAsync(
                project: project,
                value: element.InnerText,
                cancellationToken: cancellationToken
            );
        }
    }

    private void CheckFeaturesAreSpecified(in ProjectContext project, IReadOnlyList<XmlElement> features)
    {
        if (features.Any(ElementConfiguration.HasNoParentCondition))
        {
            return;
        }

        IReadOnlyList<XmlElement> configurationGroups = ProjectDataCache
            .Get(project.CsProjXml)
            .ConditionalPropertyGroups;

        if (configurationGroups.Count == 0)
        {
            this._logger.FeaturesNotSpecified(project.Name);

            return;
        }

        foreach (XmlElement propertyGroup in configurationGroups.Where(group => group["Features"] is null))
        {
            this._logger.ConfigurationDoesNotSpecifyFeatures(
                projectName: project.Name,
                configuration: propertyGroup.GetAttribute(name: "Condition")
            );
        }
    }

    private async ValueTask CheckFeaturesAsync(
        ProjectContext project,
        string value,
        CancellationToken cancellationToken
    )
    {
        IReadOnlyList<string> features =
        [
            .. value.Split(
                separator: ';',
                options: StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
            ),
        ];

        this.CheckForDuplicates(project: project, features: features);
        this.CheckRequiredFeatures(project: project, features: features);

        foreach (
            string feature in features.Where(feature =>
                !RequiredFeatures.Contains(value: feature, comparer: StringComparer.OrdinalIgnoreCase)
            )
        )
        {
            await this.CheckOtherFeatureAsync(project: project, feature: feature, cancellationToken: cancellationToken);
        }
    }

    private void CheckForDuplicates(in ProjectContext project, IReadOnlyList<string> features)
    {
        foreach (
            string duplicate in features
                .GroupBy(keySelector: GetFeatureName, comparer: StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Skip(1).Any())
                .Select(group => group.Key)
        )
        {
            this._logger.DuplicateFeature(projectName: project.Name, feature: duplicate);
        }
    }

    private void CheckRequiredFeatures(in ProjectContext project, IReadOnlyList<string> features)
    {
        foreach (
            string required in RequiredFeatures.Where(required =>
                !features.Contains(value: required, comparer: StringComparer.OrdinalIgnoreCase)
            )
        )
        {
            this._logger.MissingRequiredFeature(projectName: project.Name, feature: required);
        }
    }

    private async ValueTask CheckOtherFeatureAsync(
        ProjectContext project,
        string feature,
        CancellationToken cancellationToken
    )
    {
        if (StringComparer.OrdinalIgnoreCase.Equals(x: GetFeatureName(feature), y: RUNTIME_ASYNC))
        {
            await this.CheckRuntimeAsyncFeatureAsync(
                project: project,
                feature: feature,
                cancellationToken: cancellationToken
            );

            return;
        }

        this._logger.UnknownFeature(projectName: project.Name, feature: feature);
    }

    private async ValueTask CheckRuntimeAsyncFeatureAsync(
        ProjectContext project,
        string feature,
        CancellationToken cancellationToken
    )
    {
        if (!RuntimeAsyncValues.Contains(value: GetFeatureValue(feature), comparer: StringComparer.OrdinalIgnoreCase))
        {
            this._logger.InvalidRuntimeAsyncValue(projectName: project.Name, feature: feature);

            return;
        }

        if (!await project.SupportsRuntimeAsyncFeatureAsync(cancellationToken))
        {
            this._logger.RuntimeAsyncRequiresNet11OrLater(projectName: project.Name, feature: feature);
        }
    }

    private static string GetFeatureName(string feature)
    {
        int separator = feature.IndexOf(value: '=', comparisonType: StringComparison.Ordinal);

        return separator < 0 ? feature : feature[..separator].Trim();
    }

    private static string GetFeatureValue(string feature)
    {
        int separator = feature.IndexOf(value: '=', comparisonType: StringComparison.Ordinal);

        return separator < 0 ? string.Empty : feature[(separator + 1)..].Trim();
    }
}
