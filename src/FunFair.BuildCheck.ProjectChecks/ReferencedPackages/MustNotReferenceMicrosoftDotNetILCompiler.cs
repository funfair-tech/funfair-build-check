using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class MustNotReferenceMicrosoftDotNetILCompiler : MustNotReferencePackages
{
    public MustNotReferenceMicrosoftDotNetILCompiler(ILogger<MustNotReferenceMicrosoftDotNetILCompiler> logger)
        : base(
            ["Microsoft.DotNet.ILCompiler"],
            reason: "Implicitly referenced by the SDK when PublishAot is set; control its version through the SDK in global.json",
            logger: logger
        ) { }
}
