using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class MustNotReferenceSecurityCodeScan : MustNotReferencePackages
{
    public MustNotReferenceSecurityCodeScan(ILogger<MustNotReferenceSecurityCodeScan> logger)
        : base(["SecurityCodeScan.VS2019"], reason: "SecurityCodeScan is deprecated", logger: logger) { }
}
