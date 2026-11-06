using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using FunFair.BuildCheck.SolutionChecks.Models;

namespace FunFair.BuildCheck.SolutionChecks.Helpers;

public sealed class GlobalJsonLoader : IGlobalJsonLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        TypeInfoResolver = MustBeSerializable.Default,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        IncludeFields = false,
        WriteIndented = false,
    };

    private readonly Dictionary<string, GlobalJsonLoadResult> _cache = [with(StringComparer.Ordinal)];

    public async ValueTask<GlobalJsonLoadResult> LoadAsync(string solutionFileName, CancellationToken cancellationToken)
    {
        if (this._cache.TryGetValue(key: solutionFileName, out GlobalJsonLoadResult? cached))
        {
            return cached;
        }

        GlobalJsonLoadResult result = await LoadCoreAsync(
            solutionFileName: solutionFileName,
            cancellationToken: cancellationToken
        );

        this._cache[solutionFileName] = result;

        return result;
    }

    public void Clear()
    {
        this._cache.Clear();
    }

    [SuppressMessage(
        category: "Trimming",
        checkId: "IL2026:RequiresUnreferencedCode",
        Justification = "Options use the source generated MustBeSerializable context"
    )]
    private static async ValueTask<GlobalJsonLoadResult> LoadCoreAsync(
        string solutionFileName,
        CancellationToken cancellationToken
    )
    {
        if (!GlobalJsonHelpers.GetFileNameForSolution(solutionFileName: solutionFileName, out string? file))
        {
            return GlobalJsonNotFoundResult.Instance;
        }

        try
        {
            string content = await File.ReadAllTextAsync(path: file, cancellationToken: cancellationToken);

            GlobalJsonPacket? packet = JsonSerializer.Deserialize<GlobalJsonPacket>(
                json: content,
                options: JsonOptions
            );

            GlobalJsonInfo info = new(
                SdkVersion: packet?.Sdk?.Version,
                RollForward: packet?.Sdk?.RollForward,
                AllowPrerelease: packet?.Sdk?.AllowPrerelease
            );

            return new GlobalJsonLoadedResult(info);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception)
        {
            return new GlobalJsonReadFailedResult(file: file, exception: exception);
        }
    }
}
