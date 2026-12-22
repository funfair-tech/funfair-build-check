using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.ProjectChecks.ReferencedPackages;

public sealed class MustNotReferenceSourceLinkPackages : MustNotReferencePackages
{
    // Sort order: alphabetical, ascending, case-insensitive
    private static readonly string[] PackageIds = ["Microsoft.SourceLink.GitHub", "SourceLink.Create.CommandLine"];

    public MustNotReferenceSourceLinkPackages(ILogger<MustNotReferenceSourceLinkPackages> logger)
        : base(packageIds: PackageIds, reason: "The .NET SDK includes SourceLink from .NET 8", logger: logger) { }
}
