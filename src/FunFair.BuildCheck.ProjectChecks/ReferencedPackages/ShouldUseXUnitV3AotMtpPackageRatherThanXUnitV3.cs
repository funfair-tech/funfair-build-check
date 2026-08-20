using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3 : ShouldUseAlternatePackage
{
    public ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3(
        ILogger<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3> logger
    )
        : base(
            matchPackageId: "xunit.v3",
            usePackageId: "xunit.v3.aot.mtp-v2",
            projectType: ProjectType.Library | ProjectType.Exe,
            logger: logger
        ) { }
}
