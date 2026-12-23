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
            .AddProjectCheck<NoDuplicateProjectSettings>()
            .AddProjectCheck<DoesNotUseDotNetCliToolReference>()
            .AddProjectCheck<DoesNotUseRootNamespace>()
            .AddProjectCheck<FeaturesPolicy>()
            .AddProjectCheck<LibrariesShouldBePackablePolicy>()
            .AddProjectCheck<MustNotDisableUnexpectedWarnings>()
            .AddProjectCheck<MustNotDisableAnalyzers>()
            .AddProjectCheck<MustNotDowngradeGlobalConfig>()
            .AddProjectCheck<MustSpecifyOutputType>()
            .AddProjectCheck<NoPreReleaseNuGetPackages>()
            .AddProjectCheck<OnlyExesShouldBePublishablePolicy>()
            .AddProjectCheck<TargetFrameworkIsSetCorrectlyPolicy>()
            .RegisterGeneralTrivialProjectChecks(repositorySettings)
            .AddProjectCheck<XmlDocumentationFileRequiredPolicy>()
            .AddProjectCheck<XmlDocumentationFileProhibitedPolicy>()
            .AddProjectCheck<MustHaveIncludeAssetsOnPackageReference>()
            .AddProjectCheck<MustNotReferenceMicrosoftVisualStudioThreading>()
            .AddProjectCheck<MustNotReferenceSecurityCodeScan>()
            .AddProjectCheck<MustNotReferenceSourceLinkPackages>()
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
            .AddProjectCheck<UsingJwtAuthenticationMustIncludeIdentityModelJwt>()
            .ProjectIntegrityChecks()
            .PackagingSettings()
            .PublishingSettings()
            .AddProjectCheck<EnforceExtendedAnalyzerRulesPolicy>()
            .AddProjectCheck<ImportedPropsFilesMustExist>()
            .AddProjectCheck<ErrorPolicyWarningAsErrors>()
            .AddProjectCheck<MustHaveAsyncAnalyzerPackage>()
            .AddProjectCheck<MustHaveMeziantouAnalyzerPackage>()
            .AddProjectCheck<MustHaveDuplicateCodeAnalyzerPackage>()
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

    private static IServiceCollection ProjectIntegrityChecks(this IServiceCollection services)
    {
        return services
            .AddProjectCheck<DoesNotReferenceByDll>()
            .AddProjectCheck<HasConsistentNuGetPackages>()
            .AddProjectCheck<LibrariesShouldNotDependOnExecutables>()
            .AddProjectCheck<MustNotReferenceMicrosoftDotNetILCompiler>()
            .AddProjectCheck<MustNotReferenceObsoleteAspNetPackages>()
            .AddProjectCheck<MustNotUseAssemblyAttributeItems>()
            .AddProjectCheck<MustNotUseInternalsVisibleTo>()
            .AddProjectCheck<ReferencedProjectsMustExist>()
            .AddProjectCheck<ReferencesNugetPackageOnlyOnce>()
            .AddProjectCheck<ShouldNotRemoveFromCompilation>();
    }

    private static IServiceCollection PublishingSettings(this IServiceCollection services)
    {
        return services
            .AddProjectCheck<PublishableExesMustHavePublishAotSetPolicy>()
            .AddProjectCheck<MustNotSpecifyBothPublishAotAndPublishReadyToRunPolicy>()
            .AddProjectCheck<NativeAotProjectsMustImportNativeAotProps>()
            .AddProjectCheck<PublishableExesMustHaveRuntimeIdentifiers>()
            .RegisterPublishingTrivialProjectChecks();
    }

    private static IServiceCollection PackagingSettings(this IServiceCollection services)
    {
        return services
            .AddProjectCheck<DescriptionMetadata>()
            .AddProjectCheck<DotNetToolsMustBeNativeAotPolicy>()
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
