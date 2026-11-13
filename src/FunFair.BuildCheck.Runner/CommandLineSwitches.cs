using System;
using System.Collections.Generic;
using System.Linq;

namespace FunFair.BuildCheck.Runner;

public static class CommandLineSwitches
{
    public static bool IsSelfTest(IReadOnlyList<string> args)
    {
        return HasSwitch(args: args, "--self-test");
    }

    public static bool IsHelp(IReadOnlyList<string> args)
    {
        return HasSwitch(args: args, "--help", "-h");
    }

    private static bool HasSwitch(IReadOnlyList<string> args, params string[] switches)
    {
        return args.Any(arg => switches.Contains(value: arg, comparer: StringComparer.OrdinalIgnoreCase));
    }
}
