using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.Helpers;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed partial class MustNotDowngradeGlobalConfig : IProjectCheck
{
    private const string GlobalConfigExtension = ".globalconfig";

    private static readonly IReadOnlyList<string> ExcludedFolders = ["obj", "bin"];

    private readonly ILogger<MustNotDowngradeGlobalConfig> _logger;
    private readonly HashSet<string> _checked = [with(StringComparer.Ordinal)];
    private readonly Lock _lock = new();

    public MustNotDowngradeGlobalConfig(ILogger<MustNotDowngradeGlobalConfig> logger)
    {
        this._logger = logger;
    }

    public async ValueTask CheckAsync(ProjectContext project, CancellationToken cancellationToken)
    {
        string projectFolder = Path.GetFullPath(project.Folder);

        if (!Directory.Exists(projectFolder))
        {
            return;
        }

        string? root = ImportedProjectFiles.FindRepositoryRoot(projectFolder);

        foreach (string file in FindGlobalConfigFiles(projectFolder: projectFolder, root: root))
        {
            if (IsRootGlobalConfig(file: file, root: root) || !this.MarkChecked(file))
            {
                continue;
            }

            await this.CheckFileAsync(project: project, file: file, cancellationToken: cancellationToken);
        }
    }

    private bool MarkChecked(string file)
    {
        lock (this._lock)
        {
            return this._checked.Add(file);
        }
    }

    private async ValueTask CheckFileAsync(ProjectContext project, string file, CancellationToken cancellationToken)
    {
        string[] lines = await File.ReadAllLinesAsync(path: file, cancellationToken: cancellationToken);

        for (int index = 0; index < lines.Length; index++)
        {
            Match match = DowngradedSeverity().Match(lines[index]);

            if (match.Success)
            {
                this._logger.GlobalConfigDowngradesRule(
                    projectName: project.Name,
                    fileName: file,
                    line: index + 1,
                    ruleId: match.Groups["id"].Value,
                    severity: match.Groups["severity"].Value
                );
            }
        }
    }

    private static bool IsRootGlobalConfig(string file, string? root)
    {
        return root is not null
            && StringComparer.Ordinal.Equals(x: file, y: Path.Combine(path1: root, path2: GlobalConfigExtension));
    }

    private static IEnumerable<string> FindGlobalConfigFiles(string projectFolder, string? root)
    {
        HashSet<string> files = [with(StringComparer.Ordinal)];

        // Files in the folders above the project apply to it too.
        DirectoryInfo? current = new(projectFolder);

        while (
            current is not null
            && (
                root is null
                    ? StringComparer.Ordinal.Equals(x: current.FullName, y: projectFolder)
                    : ImportedProjectFiles.IsWithin(folder: root, path: current.FullName)
            )
        )
        {
            foreach (
                string file in Directory.EnumerateFiles(
                    path: current.FullName,
                    searchPattern: "*" + GlobalConfigExtension
                )
            )
            {
                files.Add(file);
            }

            current = current.Parent;
        }

        foreach (
            string file in Directory
                .EnumerateFiles(
                    path: projectFolder,
                    searchPattern: "*" + GlobalConfigExtension,
                    searchOption: SearchOption.AllDirectories
                )
                .Where(file => !IsExcluded(folder: projectFolder, file: file))
        )
        {
            files.Add(file);
        }

        return files.Order(StringComparer.Ordinal);
    }

    private static bool IsExcluded(string folder, string file)
    {
        string[] segments = Path.GetRelativePath(relativeTo: folder, path: file)
            .Replace(oldChar: '\\', newChar: '/')
            .Split(separator: '/');

        return segments
            .SkipLast(1)
            .Any(segment => ExcludedFolders.Contains(value: segment, comparer: StringComparer.OrdinalIgnoreCase));
    }

    [GeneratedRegex(
        @"^\s*dotnet_diagnostic\.(?<id>[^.\s=]+)\.severity\s*=\s*(?<severity>none|silent|suggestion)\s*(?:[#;].*)?$",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase,
        matchTimeoutMilliseconds: 1000
    )]
    private static partial Regex DowngradedSeverity();
}
