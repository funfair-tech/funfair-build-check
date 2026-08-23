using System;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

[Flags]
public enum ProjectType
{
    LIBRARY = 1,
    EXE = 2,
}
