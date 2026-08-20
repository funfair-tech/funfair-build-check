using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3Aot : ShouldUseAlternatePackage
{
    public ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3Aot(
        ILogger<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3Aot> logger
    )
        : base(
            matchPackageId: "xunit.v3.aot",
            usePackageId: "xunit.v3.aot.mtp-v2",
            projectType: ProjectType.Library | ProjectType.Exe,
            logger: logger
        ) { }
}
