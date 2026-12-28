using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class MustHaveEnumSourceGeneratorAnalyzerPackage : MustHaveAnalyzerPackage
{
    public MustHaveEnumSourceGeneratorAnalyzerPackage(ILogger<MustHaveEnumSourceGeneratorAnalyzerPackage> logger)
        : base(packageId: "Credfeto.Enumeration.Source.Generation", mustHave: true, logger: logger) { }
}
