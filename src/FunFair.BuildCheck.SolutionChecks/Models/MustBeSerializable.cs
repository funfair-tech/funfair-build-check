using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace FunFair.BuildCheck.SolutionChecks.Models;

[JsonSourceGenerationOptions(
    GenerationMode = JsonSourceGenerationMode.Serialization | JsonSourceGenerationMode.Metadata,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    WriteIndented = false,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    IncludeFields = false
)]
[JsonSerializable(typeof(GlobalJsonPacket))]

internal sealed partial class MustBeSerializable : JsonSerializerContext;
