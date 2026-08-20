using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3MtpOff : ShouldUseAlternatePackage
{
    public ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3MtpOff(
        ILogger<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3MtpOff> logger
    )
        : base(
            matchPackageId: "xunit.v3.mtp-off",
            usePackageId: "xunit.v3.aot.mtp-v2",
            projectType: ProjectType.Library | ProjectType.Exe,
            logger: logger
        ) { }
}
