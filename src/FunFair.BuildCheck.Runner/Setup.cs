using System;
using System.Diagnostics.CodeAnalysis;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.ProjectChecks.ReferencedPackages;
using FunFair.BuildCheck.ProjectChecks.References;
using FunFair.BuildCheck.ProjectChecks.Settings;
using FunFair.BuildCheck.SolutionChecks;
using FunFair.BuildCheck.SolutionChecks.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace FunFair.BuildCheck.Runner;

internal static class Setup
{
    public static IServiceCollection SetupSolutionChecks(this IServiceCollection services)
    {
        return services
            .AddSingleton<IGlobalJsonLoader, GlobalJsonLoader>()
            .AddSolutionCheck<GlobalJsonIsLatest>()
            .AddSolutionCheck<GlobalJsonMustSpecifyCorrectRollForwardPolicy>()
            .AddSolutionCheck<GlobalJsonMustNotAllowPreRelease>()
            .AddSolutionCheck<AllProjectsExist>()
            .AddSolutionCheck<NoOrphanedProjectsExist>();
    }

    public static IServiceCollection SetupProjectChecks(
        this IServiceCollection services,
        IRepositorySettings repositorySettings
    )
    {
        return services
            .GeneralProjectSettings(repositorySettings)
            .XmlDocumentationProjectSettings()
            .ProjectReferences()
            .ProjectIntegrityChecks()
            .PackagingSettings()
            .PublishingSettings()
            .StaticCodeAnalysis(repositorySettings);
    }

    private static IServiceCollection ProjectIntegrityChecks(this IServiceCollection services)
    {
        return services
            .AddProjectCheck<DoesNotReferenceByDll>()
            .AddProjectCheck<HasConsistentNuGetPackages>()
            .AddProjectCheck<LibrariesShouldNotDependOnExecutables>()
            .AddProjectCheck<MustNotReferenceObsoleteAspNetPackages>()
            .AddProjectCheck<MustNotUseAssemblyAttributeItems>()
            .AddProjectCheck<MustNotUseInternalsVisibleTo>()
            .AddProjectCheck<ReferencedProjectsMustExist>()
            .AddProjectCheck<ReferencesNugetPackageOnlyOnce>()
            .AddProjectCheck<ShouldNotRemoveFromCompilation>();
    }

    [SuppressMessage(
        category: "Philips.CodeAnalysis.DuplicateCodeAnalyzer",
        checkId: "PH2071: Duplicate code shape",
        Justification = "Registering Analyzers"
    )]
    private static IServiceCollection ProjectReferences(this IServiceCollection services)
    {
        return services
            .AddProjectCheck<MustHaveIncludeAssetsOnPackageReference>()
            .AddProjectCheck<MustHaveSourceLinkPackage>()
            .AddProjectCheck<MustNotReferenceMicrosoftVisualStudioThreading>()
            .AddProjectCheck<ShouldNotReferenceAllMetaPackagesInPackableProjects>()
            .AddProjectCheck<ShouldUseAbstractionsCachingPackage>()
            .AddProjectCheck<ShouldUseAbstractionsConfigurationPackage>()
            .AddProjectCheck<ShouldUseAbstractionsDependencyInjectionPackage>()
            .AddProjectCheck<ShouldUseAbstractionsExtensionHostingPackage>()
            .AddProjectCheck<ShouldUseAbstractionsFileProvidersPackage>()
            .AddProjectCheck<ShouldUseAbstractionsLoggingPackage>()
            .AddProjectCheck<ShouldUseNSubstituteRatherThanMoqPackage>()
            .AddProjectCheck<ShouldUseCredfetoVersionInformationGeneratorRatherThanThisAssemblyAssemblyInfo>()
            .AddProjectCheck<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV2>()
            .AddProjectCheck<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3>()
            .AddProjectCheck<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3MtpV2>()
            .AddProjectCheck<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3MtpOff>()
            .AddProjectCheck<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3Aot>()
            .AddProjectCheck<ShouldUseXUnitV3AotMtpPackageRatherThanXUnitV3AotMtpOff>()
            .AddProjectCheck<UsingJwtAuthenticationMustIncludeIdentityModelJwt>();
    }

    private static IServiceCollection XmlDocumentationProjectSettings(this IServiceCollection services)
    {
        return services
            .AddProjectCheck<XmlDocumentationFileRequiredPolicy>()
            .AddProjectCheck<XmlDocumentationFileProhibitedPolicy>();
    }

    [SuppressMessage(
        category: "Philips.CodeAnalysis.DuplicateCodeAnalyzer",
        checkId: "PH2071: Duplicate code shape",
        Justification = "Registering Analyzers"
    )]
    private static IServiceCollection GeneralProjectSettings(
        this IServiceCollection services,
        IRepositorySettings repositorySettings
    )
    {
        return services
            .AddProjectCheck<NoDuplicateProjectSettings>()
            .AddProjectCheck<DoesNotUseDotNetCliToolReference>()
            .AddProjectCheck<DoesNotUseRootNamespace>()
            .AddProjectCheck<LibrariesShouldBePackablePolicy>()
            .AddProjectCheck<MustNotDisableUnexpectedWarnings>()
            .AddProjectCheck<MustSpecifyOutputType>()
            .AddProjectCheck<NoPreReleaseNuGetPackages>()
            .AddProjectCheck<OnlyExesShouldBePublishablePolicy>()
            .AddProjectCheck<TargetFrameworkIsSetCorrectlyPolicy>()
            .RegisterGeneralTrivialProjectChecks(repositorySettings);
    }

    private static IServiceCollection PublishingSettings(this IServiceCollection services)
    {
        return services
            .AddProjectCheck<PublishableExesMustHavePublishAotSetPolicy>()
            .AddProjectCheck<MustNotSpecifyBothPublishAotAndPublishReadyToRunPolicy>()
            .AddProjectCheck<PublishableExesMustHaveRuntimeIdentifiers>()
            .RegisterPublishingTrivialProjectChecks();
    }

    private static IServiceCollection PackagingSettings(this IServiceCollection services)
    {
        return services
            .AddProjectCheck<DescriptionMetadata>()
            .AddProjectCheck<DotNetToolsMustBePublishablePolicy>()
            .AddProjectCheck<DotNetToolsMustNotDisableRidSpecificPackagesPolicy>()
            .AddProjectCheck<SymbolPackageFormatPolicy>()
            .AddProjectCheck<ImportCommonProps>()
            .AddProjectCheck<IsTransformWebConfigDisabledShouldBeTrueForWebLibraryProjects>()
            .AddProjectCheck<PackableLibrariesShouldNotDependOnNonPackable>()
            .AddProjectCheck<WarnOnPackingNonPackableProjectMetadata>()
            .AddProjectCheck<PackageTagsMetadata>()
            .AddProjectCheck<RepositoryUrlMetadata>()
            .RegisterPackagingTrivialProjectChecks();
    }

    [SuppressMessage(
        category: "Philips.CodeAnalysis.DuplicateCodeAnalyzer",
        checkId: "PH2071: Duplicate code shape",
        Justification = "Registering Analyzers"
    )]
    private static IServiceCollection StaticCodeAnalysis(
        this IServiceCollection services,
        IRepositorySettings repositorySettings
    )
    {
        return services
            .AddProjectCheck<EnforceExtendedAnalyzerRulesPolicy>()
            .AddProjectCheck<ErrorPolicyWarningAsErrors>()
            .AddProjectCheck<MustHaveAsyncAnalyzerPackage>()
            .AddProjectCheck<MustHaveMeziantouAnalyzerPackage>()
            .AddProjectCheck<MustHaveDuplicateCodeAnalyzerPackage>()
            .AddProjectCheck<MustHaveSecurityCodeScanAnalyzerPackage>()
            .AddProjectCheck<MustHaveSmartAnalyzerPackage>()
            .AddProjectCheck<MustHavePhilipsMaintainabilityAnalyzerPackage>()
            .AddProjectCheck<MustHaveRoslynatorAnalyzersPackage>()
            .AddProjectCheck<MustHaveSonarAnalyzerPackage>()
            .AddProjectCheck<MustHaveThreadingAnalyzerPackage>()
            .AddProjectCheck<MustHaveToStringWithoutOverrideAnalyzerPackage>()
            .AddProjectCheck<MustNotHaveFxCopAnalyzerPackage>()
            .AddProjectCheck<NuGetAuditLevelPolicy>()
            .AddProjectCheck<ProjectsShouldHaveTrimAnalyzerConfiguredPolicy>()
            .AddProjectCheck<MustHaveMicrosoftSbomTargetsAnalyzerPackage>()
            .AddEnumSourceGeneratorAnalyzerPackage(repositorySettings: repositorySettings)
            .AddUnitTestAnalysers(repositorySettings: repositorySettings)
            .AddFunFairCodeAnalysisRequirements(repositorySettings: repositorySettings)
            .RegisterStaticCodeAnalysisTrivialProjectChecks();
    }

    private static IServiceCollection AddFunFairCodeAnalysisRequirements(
        this IServiceCollection services,
        IRepositorySettings repositorySettings
    )
    {
        return repositorySettings.IsCodeAnalysisSolution
            ? services
            : services.AddProjectCheck<MustHaveFunFairCodeAnalysisPackage>();
    }

    private static IServiceCollection AddEnumSourceGeneratorAnalyzerPackage(
        this IServiceCollection services,
        IRepositorySettings repositorySettings
    )
    {
        return repositorySettings.MustHaveEnumSourceGeneratorAnalyzerPackage
            ? services
            : services.AddProjectCheck<MustHaveEnumSourceGeneratorAnalyzerPackage>();
    }

    private static IServiceCollection AddUnitTestAnalysers(
        this IServiceCollection services,
        IRepositorySettings repositorySettings
    )
    {
        if (repositorySettings.IsUnitTestBase)
        {
            return services;
        }

        return services
            .AddProjectCheck<UsingNSubstituteMustIncludeAnalyzer>()
            .AddProjectCheck<UsingXUnitMustIncludeVisualStudioTestPlatform>()
            .AddProjectCheck<MustNotReferenceTeamCityTestAdapter>()
            .AddProjectCheck<MustNotUseReferenceCoverlet>()
            .AddProjectCheck<TestProjectsMustImportUnitTestsProps>()
            .AddProjectCheck<UsingXUnitV2MustIncludeAnalyzer>()
            .AddProjectCheck<UsingXUnitV3MustIncludeAnalyzer>()
            .AddProjectCheck<UsingXUnitV3ExtensibilityMustIncludeAnalyzer>()
            .AddProjectCheck<XUnitV3ProjectsShouldDefineTestingPlatformDotnetTestSupport>()
            .AddProjectCheck<XUnitV3ProjectsShouldDefineIsTestingPlatformApplication>()
            .RegisterUnitTestTrivialProjectChecks();
    }

    private static IServiceCollection AddProjectCheck<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T
    >(this IServiceCollection services)
        where T : class, IProjectCheck
    {
        Console.WriteLine($"* Project Check: {typeof(T).Name}");

        return services.AddSingleton<IProjectCheck, T>();
    }

    private static IServiceCollection AddSolutionCheck<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T
    >(this IServiceCollection services)
        where T : class, ISolutionCheck
    {
        Console.WriteLine($"* Solution Check: {typeof(T).Name}");

        return services.AddSingleton<ISolutionCheck, T>();
    }
}
