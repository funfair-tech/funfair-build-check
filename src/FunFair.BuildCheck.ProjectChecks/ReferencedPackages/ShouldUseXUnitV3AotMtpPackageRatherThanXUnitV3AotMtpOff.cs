using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3AotMtpOff : ShouldUseAlternatePackage
{
    public ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3AotMtpOff(
        ILogger<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3AotMtpOff> logger
    )
        : base(
            matchPackageId: "xunit.v3.aot.mtp-off",
            usePackageId: "xunit.v3.aot.mtp-v2",
            projectType: ProjectType.Library | ProjectType.Exe,
            logger: logger
        ) { }
}
