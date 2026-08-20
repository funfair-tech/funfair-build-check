using System;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

[Flags]
public enum ProjectType
{
    Library = 1,
    Exe = 2,
}
