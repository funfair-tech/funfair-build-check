using System.Diagnostics;

namespace FunFair.BuildCheck.Runner;

[DebuggerDisplay("Solution={Solution}, WarningAsErrors={WarningAsErrors}, PreReleaseBuild={PreReleaseBuild}")]
public sealed record CommandLineOptions(string Solution, string WarningAsErrors, string PreReleaseBuild);
