using System;
using System.Diagnostics;

namespace FunFair.BuildCheck.ProjectChecks.Settings;

[DebuggerDisplay("Raw={Raw}, Name={Name}, Value={Value}")]
internal readonly record struct FeatureEntry(string Raw, string Name, string Value)
{
    public static FeatureEntry Parse(string raw)
    {
        int separator = raw.IndexOf(value: '=', comparisonType: StringComparison.Ordinal);

        if (separator < 0)
        {
            return new(Raw: raw, Name: raw, Value: string.Empty);
        }

        return new(Raw: raw, Name: raw[..separator].Trim(), Value: raw[(separator + 1)..].Trim());
    }
}
