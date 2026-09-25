using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;

namespace FunFair.BuildCheck.ProjectChecks.Helpers;

internal static class RuntimeAsyncSupportHelpers
{
    private const int MINIMUM_RUNTIME_ASYNC_MAJOR_VERSION = 11;
    private const string GLOBAL_JSON_FILE_NAME = "global.json";

    private static readonly JsonDocumentOptions GlobalJsonOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    /// <summary>
    ///     Determines whether every target framework of the project is one that supports <c>runtime-async</c>
    ///     (net11.0 or later).
    /// </summary>
    /// <remarks>
    ///     The frameworks declared in the project file are used when present.  Otherwise the major version of the
    ///     SDK in the nearest <c>global.json</c> is used as the target framework.  If neither is available, the
    ///     project is treated as not supporting it.
    /// </remarks>
    public static async ValueTask<bool> SupportsRuntimeAsyncFeatureAsync(
        this ProjectContext project,
        CancellationToken cancellationToken
    )
    {
        IReadOnlyList<string> frameworks = GetDeclaredTargetFrameworks(project);

        if (frameworks.Count != 0)
        {
            return frameworks.All(IsRuntimeAsyncCapableFramework);
        }

        int? sdkMajorVersion = await GetSdkMajorVersionFromGlobalJsonAsync(
            projectFolder: project.Folder,
            cancellationToken: cancellationToken
        );

        return sdkMajorVersion >= MINIMUM_RUNTIME_ASYNC_MAJOR_VERSION;
    }

    private static IReadOnlyList<string> GetDeclaredTargetFrameworks(in ProjectContext project)
    {
        XmlNodeList? nodes = project.CsProjXml.SelectNodes(
            "/Project/PropertyGroup/TargetFramework | /Project/PropertyGroup/TargetFrameworks"
        );

        return
        [
            .. nodes
                ?.OfType<XmlElement>()
                .SelectMany(node =>
                    node.InnerText.Split(
                        separator: ';',
                        options: StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
                    )
                )
                ?? [],
        ];
    }

    private static bool IsRuntimeAsyncCapableFramework(string framework)
    {
        const string prefix = "net";

        if (!framework.StartsWith(value: prefix, comparisonType: StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        ReadOnlySpan<char> version = framework.AsSpan(prefix.Length);
        int dot = version.IndexOf('.');

        return dot > 0
            && TryParseMajorVersion(major: version[..dot], out int majorVersion)
            && majorVersion >= MINIMUM_RUNTIME_ASYNC_MAJOR_VERSION;
    }

    private static async ValueTask<int?> GetSdkMajorVersionFromGlobalJsonAsync(
        string projectFolder,
        CancellationToken cancellationToken
    )
    {
        string? globalJson = FindNearestGlobalJson(projectFolder);

        if (globalJson is null)
        {
            return null;
        }

        try
        {
            string content = await File.ReadAllTextAsync(path: globalJson, cancellationToken: cancellationToken);

            using (JsonDocument document = JsonDocument.Parse(json: content, options: GlobalJsonOptions))
            {
                return ExtractSdkMajorVersion(document.RootElement);
            }
        }
        catch (Exception exception) when (exception is JsonException or IOException)
        {
            // an unreadable or malformed global.json cannot tell us the framework
            return null;
        }
    }

    private static int? ExtractSdkMajorVersion(in JsonElement root)
    {
        if (
            root.ValueKind == JsonValueKind.Object
            && root.TryGetProperty(propertyName: "sdk", out JsonElement sdk)
            && sdk.ValueKind == JsonValueKind.Object
            && sdk.TryGetProperty(propertyName: "version", out JsonElement version)
            && version.ValueKind == JsonValueKind.String
        )
        {
            return ParseMajorVersion(version.GetString());
        }

        return null;
    }

    private static int? ParseMajorVersion(string? version)
    {
        if (string.IsNullOrWhiteSpace(version))
        {
            return null;
        }

        ReadOnlySpan<char> span = version.AsSpan();
        int dot = span.IndexOf('.');
        ReadOnlySpan<char> major = dot < 0 ? span : span[..dot];

        if (TryParseMajorVersion(major: major, out int value))
        {
            return value;
        }

        return null;
    }

    private static bool TryParseMajorVersion(ReadOnlySpan<char> major, out int value)
    {
        return int.TryParse(s: major, style: NumberStyles.None, provider: CultureInfo.InvariantCulture, out value);
    }

    private static string? FindNearestGlobalJson(string projectFolder)
    {
        string? folder = projectFolder;

        while (!string.IsNullOrWhiteSpace(folder))
        {
            string candidate = Path.Combine(path1: folder, path2: GLOBAL_JSON_FILE_NAME);

            if (File.Exists(candidate))
            {
                return candidate;
            }

            folder = Path.GetDirectoryName(folder);
        }

        return null;
    }
}
