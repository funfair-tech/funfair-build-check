using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using ConsoleAppFramework;

namespace FunFair.BuildCheck.Runner;

public static class CommandLineParser
{
    // ConsoleAppFramework derives kebab-case option names; these are the spellings callers (e.g. funfair-server-template) already use.
    private static readonly FrozenDictionary<string, string> LegacyAliases = new Dictionary<string, string>(
        StringComparer.OrdinalIgnoreCase
    )
    {
        ["-Solution"] = "--solution",
        ["-WarningAsErrors"] = "--warning-as-errors",
        ["--WarningAsErrors"] = "--warning-as-errors",
        ["-PreReleaseBuild"] = "--pre-release-build",
        ["--PreReleaseBuild"] = "--pre-release-build",
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    public static CommandLineOptions? Parse(IReadOnlyList<string> args)
    {
        CommandLineCapture capture = new();

        // ConsoleApp.Run sets the process exit code when parsing fails; failure is reported by returning null instead.
        int exitCode = Environment.ExitCode;

        ConsoleApp.Run(NormaliseAliases(args), capture.Capture);

        Environment.ExitCode = exitCode;

        return capture.Options;
    }

    private static string[] NormaliseAliases(IReadOnlyList<string> args)
    {
        string[] normalised = new string[args.Count];

        for (int index = 0; index < args.Count; index++)
        {
            string arg = args[index];
            normalised[index] = LegacyAliases.TryGetValue(key: arg, out string? canonical) ? canonical : arg;
        }

        return normalised;
    }

    private sealed class CommandLineCapture
    {
        public CommandLineOptions? Options { get; private set; }

        public void Capture(string solution = "", string warningAsErrors = "", string preReleaseBuild = "")
        {
            this.Options = new(Solution: solution, WarningAsErrors: warningAsErrors, PreReleaseBuild: preReleaseBuild);
        }
    }
}
