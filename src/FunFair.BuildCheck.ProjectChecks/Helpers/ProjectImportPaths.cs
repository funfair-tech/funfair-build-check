using System;
using System.IO;
using FunFair.BuildCheck.Helpers;
using FunFair.BuildCheck.Interfaces;

namespace FunFair.BuildCheck.ProjectChecks.Helpers;

internal static class ProjectImportPaths
{
    private const string SOLUTION_DIR = "$(SolutionDir)";

    public static bool IsImportFileMissing(
        in this ProjectContext project,
        string projectImport,
        string solutionDirectory,
        out string importFile
    )
    {
        string? resolved = Resolve(
            projectImport: projectImport,
            projectFolder: project.Folder,
            solutionDirectory: solutionDirectory
        );

        importFile = resolved ?? projectImport;

        return resolved is not null && !File.Exists(resolved);
    }

    private static string? Resolve(string projectImport, string projectFolder, string solutionDirectory)
    {
        if (projectImport.StartsWith(value: SOLUTION_DIR, comparisonType: StringComparison.OrdinalIgnoreCase))
        {
            return string.IsNullOrWhiteSpace(solutionDirectory)
                ? null
                : Combine(basePath: solutionDirectory, relativePath: projectImport[SOLUTION_DIR.Length..]);
        }

        return Combine(basePath: projectFolder, relativePath: projectImport);
    }

    private static string? Combine(string basePath, string relativePath)
    {
        // Imports built from any other MSBuild property cannot be evaluated here, so they are not checked.
        if (relativePath.Contains(value: "$(", comparisonType: StringComparison.Ordinal))
        {
            return null;
        }

        return Path.GetFullPath(path: PathHelpers.ConvertToNative(relativePath), basePath: basePath);
    }
}
