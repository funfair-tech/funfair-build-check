using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;

namespace FunFair.BuildCheck.ProjectChecks.Helpers;

internal static class ImportedProjectFiles
{
    private const string MsBuildThisFileDirectory = "$(MSBuildThisFileDirectory)";

    private static readonly IReadOnlyList<string> DirectoryBuildFileNames =
    [
        "Directory.Build.props",
        "Directory.Build.targets",
    ];

    private static readonly IReadOnlyList<string> BuildOutputFolders = ["obj", "bin"];

    public static async ValueTask<IReadOnlyList<ImportedProjectFile>> LoadAsync(
        ProjectContext project,
        IProjectXmlLoader projectXmlLoader,
        CancellationToken cancellationToken
    )
    {
        string projectFolder = Path.GetFullPath(project.Folder);
        string boundary = FindRepositoryRoot(projectFolder) ?? projectFolder;

        List<ImportedProjectFile> found = [];
        HashSet<string> seen = [with(StringComparer.Ordinal)];
        Queue<ImportedProjectFile> pending = new();

        foreach (string path in DirectoryBuildCandidates(projectFolder: projectFolder, boundary: boundary))
        {
            await AddAsync(path);
        }

        foreach (
            string path in ResolveImports(xml: project.CsProjXml, containingFolder: projectFolder, boundary: boundary)
        )
        {
            await AddAsync(path);
        }

        while (pending.TryDequeue(out ImportedProjectFile? current))
        {
            string folder = Path.GetDirectoryName(current.Path) ?? projectFolder;

            foreach (string path in ResolveImports(xml: current.Xml, containingFolder: folder, boundary: boundary))
            {
                await AddAsync(path);
            }
        }

        return found;

        async ValueTask AddAsync(string path)
        {
            if (!File.Exists(path) || !seen.Add(path))
            {
                return;
            }

            XmlDocument? xml = await TryLoadAsync(
                path: path,
                projectXmlLoader: projectXmlLoader,
                cancellationToken: cancellationToken
            );

            if (xml is null)
            {
                return;
            }

            ImportedProjectFile file = new(Path: path, Xml: xml);
            found.Add(file);
            pending.Enqueue(file);
        }
    }

    public static string? FindRepositoryRoot(string folder)
    {
        DirectoryInfo? current = new(folder);

        while (current is not null)
        {
            string git = Path.Combine(path1: current.FullName, path2: ".git");

            if (Directory.Exists(git) || File.Exists(git))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        return null;
    }

    public static bool IsInBuildOutputFolder(string folder, string file)
    {
        return Path.GetRelativePath(relativeTo: folder, path: file)
            .Replace(oldChar: '\\', newChar: '/')
            .Split(separator: '/')
            .SkipLast(1)
            .Any(segment => BuildOutputFolders.Contains(value: segment, comparer: StringComparer.OrdinalIgnoreCase));
    }

    public static bool IsWithin(string folder, string path)
    {
        string relative = Path.GetRelativePath(relativeTo: folder, path: path);

        return !relative.StartsWith(value: "..", comparisonType: StringComparison.Ordinal)
            && !Path.IsPathRooted(relative);
    }

    private static async ValueTask<XmlDocument?> TryLoadAsync(
        string path,
        IProjectXmlLoader projectXmlLoader,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await projectXmlLoader.LoadAsync(path: path, cancellationToken: cancellationToken);
        }
        catch (XmlException)
        {
            // Not valid MSBuild xml, so there is nothing to evaluate.
            return null;
        }
    }

    private static IEnumerable<string> DirectoryBuildCandidates(string projectFolder, string boundary)
    {
        DirectoryInfo? current = new(projectFolder);

        while (current is not null && IsWithin(folder: boundary, path: current.FullName))
        {
            foreach (string name in DirectoryBuildFileNames)
            {
                yield return Path.Combine(path1: current.FullName, path2: name);
            }

            current = current.Parent;
        }
    }

    private static IEnumerable<string> ResolveImports(XmlDocument xml, string containingFolder, string boundary)
    {
        XmlNodeList? imports = xml.SelectNodes("//Import[@Project]");

        if (imports is null)
        {
            yield break;
        }

        foreach (XmlElement import in imports.OfType<XmlElement>())
        {
            string? resolved = ResolveImport(
                value: import.GetAttribute(name: "Project"),
                containingFolder: containingFolder,
                boundary: boundary
            );

            if (resolved is not null)
            {
                yield return resolved;
            }
        }
    }

    private static string? ResolveImport(string value, string containingFolder, string boundary)
    {
        string path = value.Replace(
            oldValue: MsBuildThisFileDirectory,
            containingFolder + Path.DirectorySeparatorChar,
            comparisonType: StringComparison.OrdinalIgnoreCase
        );

        if (
            string.IsNullOrWhiteSpace(path)
            || path.Contains(value: "$(", comparisonType: StringComparison.Ordinal)
            || path.AsSpan().Contains(value: '*')
        )
        {
            return null;
        }

        string native = path.Replace(oldChar: '\\', newChar: Path.DirectorySeparatorChar);
        string fullPath = Path.GetFullPath(path: native, basePath: containingFolder);

        return IsWithin(folder: boundary, path: fullPath) ? fullPath : null;
    }
}
