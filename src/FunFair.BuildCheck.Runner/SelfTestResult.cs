using System.Diagnostics;

namespace FunFair.BuildCheck.Runner;

[DebuggerDisplay("Succeeded={Succeeded}, Message={Message}")]
public readonly record struct SelfTestResult(bool Succeeded, string Message);
