using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3MtpV2 : ShouldUseAlternatePackage
{
    public ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3MtpV2(
        ILogger<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3MtpV2> logger
    )
        : base(
            matchPackageId: "xunit.v3.mtp-v2",
            usePackageId: "xunit.v3.aot.mtp-v2",
            projectType: ProjectType.Library | ProjectType.Exe,
            logger: logger
        ) { }
}
