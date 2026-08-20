using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV2 : ShouldUseAlternatePackage
{
    public ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV2(
        ILogger<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV2> logger
    )
        : base(
            matchPackageId: "xunit",
            usePackageId: "xunit.v3.aot.mtp-v2",
            projectType: ProjectType.Library | ProjectType.Exe,
            logger: logger
        ) { }
}
