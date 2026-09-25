using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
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
        ProjectValueHelpers.CheckNode(project: project, nodePresence: "Features", logger: this._logger);

        IReadOnlyList<string> runtimeAsyncFeatures = this.CheckFeatureValues(project);

        if (runtimeAsyncFeatures.Count == 0)
        {
            return;
        }

        if (!await project.SupportsRuntimeAsyncFeatureAsync(cancellationToken))
        {
            foreach (string feature in runtimeAsyncFeatures)
            {
                this._logger.RuntimeAsyncRequiresNet11OrLater(projectName: project.Name, feature: feature);
            }
        }
    }

    private IReadOnlyList<string> CheckFeatureValues(in ProjectContext project)
    {
        List<string> runtimeAsyncFeatures = [];

        foreach (
            XmlElement element in project.CsProjXml.SelectNodes("/Project/PropertyGroup/Features")?.OfType<XmlElement>()
                ?? []
        )
        {
            IReadOnlyList<FeatureEntry> features =
            [
                .. element
                    .InnerText.Split(
                        separator: ';',
                        options: StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
                    )
                    .Select(FeatureEntry.Parse),
            ];

            this.CheckForDuplicates(project: project, features: features);
            this.CheckRequiredFeatures(project: project, features: features);
            runtimeAsyncFeatures.AddRange(this.CheckOtherFeatures(project: project, features: features));
        }

        return runtimeAsyncFeatures;
    }

    private void CheckForDuplicates(in ProjectContext project, IReadOnlyList<FeatureEntry> features)
    {
        foreach (
            string duplicate in features
                .GroupBy(keySelector: feature => feature.Name, comparer: StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Skip(1).Any())
                .Select(group => group.Key)
        )
        {
            this._logger.DuplicateFeature(projectName: project.Name, feature: duplicate);
        }
    }

    private void CheckRequiredFeatures(in ProjectContext project, IReadOnlyList<FeatureEntry> features)
    {
        foreach (
            string required in RequiredFeatures.Where(required =>
                !features.Any(feature => StringComparer.OrdinalIgnoreCase.Equals(x: feature.Raw, y: required))
            )
        )
        {
            this._logger.MissingRequiredFeature(projectName: project.Name, feature: required);
        }
    }

    private IReadOnlyList<string> CheckOtherFeatures(in ProjectContext project, IReadOnlyList<FeatureEntry> features)
    {
        List<string> runtimeAsyncFeatures = [];

        foreach (FeatureEntry feature in features.Where(feature => !IsRequired(feature)))
        {
            if (!StringComparer.OrdinalIgnoreCase.Equals(x: feature.Name, y: RUNTIME_ASYNC))
            {
                this._logger.UnknownFeature(projectName: project.Name, feature: feature.Raw);
            }
            else if (RuntimeAsyncValues.Contains(value: feature.Value, comparer: StringComparer.OrdinalIgnoreCase))
            {
                runtimeAsyncFeatures.Add(feature.Raw);
            }
            else
            {
                this._logger.InvalidRuntimeAsyncValue(projectName: project.Name, feature: feature.Raw);
            }
        }

        return runtimeAsyncFeatures;
    }

    private static bool IsRequired(in FeatureEntry feature)
    {
        return RequiredFeatures.Contains(value: feature.Raw, comparer: StringComparer.OrdinalIgnoreCase);
    }
}
