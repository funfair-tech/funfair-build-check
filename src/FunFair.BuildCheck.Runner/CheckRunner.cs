using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Helpers;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.Runner.LoggingExtensions;
using FunFair.BuildCheck.Runner.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FunFair.BuildCheck.Runner;

public static class CheckRunner
{
    private static readonly Regex ProjectReferenceRegex = SourceGenerated.ProjectReferenceRegex();

    public static async ValueTask<int> CheckAsync(
        string solutionFileName,
        bool warningsAsErrors,
        IFrameworkSettings frameworkSettings,
        IProjectClassifier projectClassifier,
        ICheckConfiguration checkConfiguration,
        Func<IServiceCollection, IServiceProvider> buildServiceProvider,
        ILogger logger,
        CancellationToken cancellationToken
    )
    {
        IReadOnlyList<SolutionProject> projects = await LoadProjectsAsync(
            solution: solutionFileName,
            cancellationToken: cancellationToken
        );
        IServiceProvider services = Setup(
            warningsAsErrors: warningsAsErrors,
            projects: projects,
            solutionDirectory: GetSolutionDirectory(solutionFileName),
            frameworkSettings: frameworkSettings,
            projectClassifier: projectClassifier,
            checkConfiguration: checkConfiguration,
            buildServiceProvider: buildServiceProvider,
            logger: logger
        );

        ITrackingLogger logging = services.GetRequiredService<ITrackingLogger>();

        await PerformChecksAsync(
            services: services,
            solutionFileName: solutionFileName,
            logging: logging,
            cancellationToken: cancellationToken
        );

        return (int)logging.Errors;
    }

    public static SelfTestResult SelfTest(
        IFrameworkSettings frameworkSettings,
        IProjectClassifier projectClassifier,
        Func<IServiceCollection, IServiceProvider> buildServiceProvider,
        ILogger logger
    )
    {
        try
        {
            IServiceProvider services = Setup(
                warningsAsErrors: false,
                projects: [],
                solutionDirectory: string.Empty,
                frameworkSettings: frameworkSettings,
                projectClassifier: projectClassifier,
                checkConfiguration: new CheckConfiguration(PreReleaseBuild: false, AllowPackageVersionMismatch: false),
                buildServiceProvider: buildServiceProvider,
                logger: logger
            );

            ResolveAllServices(services);

            return new(Succeeded: true, Message: "Self-test passed.");
        }
        catch (Exception exception)
        {
            return new(Succeeded: false, Message: $"Self-test failed: {ToSingleLine(exception.Message)}");
        }
    }

    private static void ResolveAllServices(IServiceProvider services)
    {
        _ = services.GetRequiredService<ITrackingLogger>();
        _ = services.GetRequiredService<IProjectXmlLoader>();
        _ = services.GetRequiredService<IRepositorySettings>();
        _ = services.GetRequiredService<ICheckConfiguration>();
        _ = RegisteredSolutionChecks(services);
        _ = RegisteredProjectChecks(services);
    }

    private static string ToSingleLine(string message)
    {
        return string.Join(
            separator: ' ',
            message.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        );
    }

    private static async ValueTask PerformChecksAsync(
        IServiceProvider services,
        string solutionFileName,
        ITrackingLogger logging,
        CancellationToken cancellationToken
    )
    {
        IProjectXmlLoader projectXmlLoader = services.GetRequiredService<IProjectXmlLoader>();
        IReadOnlyList<ISolutionCheck> solutionChecks = RegisteredSolutionChecks(services);
        IReadOnlyList<IProjectCheck> projectChecks = RegisteredProjectChecks(services);

        await TestSolutionAsync(
            solutionFileName: solutionFileName,
            solutionChecks: solutionChecks,
            cancellationToken: cancellationToken
        );

        IReadOnlyList<SolutionProject> projects = services.GetRequiredService<IReadOnlyList<SolutionProject>>();

        foreach (SolutionProject project in projects)
        {
            await CheckProjectAsync(
                project: project,
                projectXmlLoader: projectXmlLoader,
                projectChecks: projectChecks,
                logging: logging,
                cancellationToken: cancellationToken
            );
        }
    }

    private static async ValueTask TestSolutionAsync(
        string solutionFileName,
        IReadOnlyList<ISolutionCheck> solutionChecks,
        CancellationToken cancellationToken
    )
    {
        foreach (ISolutionCheck check in solutionChecks)
        {
            await check.CheckAsync(solutionFileName: solutionFileName, cancellationToken: cancellationToken);
        }
    }

    private static async ValueTask CheckProjectAsync(
        SolutionProject project,
        IProjectXmlLoader projectXmlLoader,
        IReadOnlyList<IProjectCheck> projectChecks,
        ITrackingLogger logging,
        CancellationToken cancellationToken
    )
    {
        logging.LogCheckingProject(project.DisplayName);

        string? projectFolder = Path.GetDirectoryName(project.FileName);

        if (string.IsNullOrEmpty(projectFolder))
        {
            logging.LogCouldNotGetBasePathOfProject(project.FileName);

            return;
        }

        XmlDocument doc = await projectXmlLoader.LoadAsync(
            path: project.FileName,
            cancellationToken: cancellationToken
        );

        ProjectContext projectContext = new(project.DisplayName, projectFolder, doc);

        await TestProjectAsync(
            projectChecks: projectChecks,
            project: projectContext,
            cancellationToken: cancellationToken
        );
    }

    private static async ValueTask TestProjectAsync(
        IReadOnlyList<IProjectCheck> projectChecks,
        ProjectContext project,
        CancellationToken cancellationToken
    )
    {
        foreach (IProjectCheck check in projectChecks)
        {
            await check.CheckAsync(project: project, cancellationToken: cancellationToken);
        }
    }

    private static string GetSolutionDirectory(string solutionFileName)
    {
        return Path.GetDirectoryName(Path.GetFullPath(solutionFileName)) ?? string.Empty;
    }

    private static IServiceProvider Setup(
        bool warningsAsErrors,
        IReadOnlyList<SolutionProject> projects,
        string solutionDirectory,
        IFrameworkSettings frameworkSettings,
        IProjectClassifier projectClassifier,
        ICheckConfiguration checkConfiguration,
        Func<IServiceCollection, IServiceProvider> buildServiceProvider,
        ILogger logger
    )
    {
        IRepositorySettings wrappedRepositorySettings = new RepositorySettings(
            frameworkSettings: frameworkSettings,
            projectClassifier: projectClassifier,
            projects: projects,
            solutionDirectory: solutionDirectory
        );

        TrackingLogger trackingLogger = new(
            warningsAsErrors: warningsAsErrors,
            logger: new LoggerProxy<TrackingLogger>(logger)
        );

        return buildServiceProvider(
            new ServiceCollection()
                .AddSingleton(wrappedRepositorySettings)
                .AddSingleton<ILogger>(trackingLogger)
                .AddSingleton<ITrackingLogger>(trackingLogger)
                .AddSingleton(typeof(ILogger<>), typeof(LoggerProxy<>))
                .AddSingleton(projects)
                .AddSingleton<IProjectXmlLoader, ProjectXmlLoader>()
                .SetupSolutionChecks()
                .SetupProjectChecks(repositorySettings: wrappedRepositorySettings)
                .AddSingleton(checkConfiguration)
        );
    }

    private static ValueTask<IReadOnlyList<SolutionProject>> LoadProjectsAsync(
        string solution,
        in CancellationToken cancellationToken
    )
    {
        if (StringComparer.OrdinalIgnoreCase.Equals(Path.GetExtension(solution), y: ".sln"))
        {
            return LoadLegacySolutionProjectsAsync(solution, cancellationToken);
        }

        if (StringComparer.OrdinalIgnoreCase.Equals(Path.GetExtension(solution), y: ".slnx"))
        {
            return LoadXmlSolutionProjectsAsync(solution, cancellationToken);
        }

        throw new ArgumentOutOfRangeException(nameof(solution), solution, "Not a .sln or .slnx file");
    }

    private static async ValueTask<IReadOnlyList<SolutionProject>> LoadXmlSolutionProjectsAsync(
        string solution,
        CancellationToken cancellationToken
    )
    {
        string? basePath = Path.GetDirectoryName(solution);

        if (string.IsNullOrEmpty(basePath))
        {
            throw new ArgumentOutOfRangeException(nameof(solution), solution, "Could not get solution directory");
        }

        XmlDocument xmlDocument = await LoadXmlSolutionAsync(solution, cancellationToken);

        XmlNodeList? projectNodes = xmlDocument.SelectNodes("/Solution//Project");

        if (projectNodes is null)
        {
            return [];
        }

        return [.. projectNodes.Cast<XmlElement>().Select(ExtractProject)];

        SolutionProject ExtractProject(XmlElement xmlElement)
        {
            string fileName = xmlElement.GetAttribute("Path");
            string displayName = Path.GetFileNameWithoutExtension(fileName);

            Console.WriteLine($" * {displayName} = {fileName}");

            string fullPath = Path.Combine(path1: basePath, PathHelpers.ConvertToNative(fileName));
            Console.WriteLine($"    - {fullPath}");

            return new(FileName: fullPath, DisplayName: displayName);
        }
    }

    private static async ValueTask<XmlDocument> LoadXmlSolutionAsync(string path, CancellationToken cancellationToken)
    {
        string content = await File.ReadAllTextAsync(
            path: path,
            encoding: Encoding.UTF8,
            cancellationToken: cancellationToken
        );
        XmlDocument doc = new();

        doc.LoadXml(content);

        return doc;
    }

    private static async ValueTask<IReadOnlyList<SolutionProject>> LoadLegacySolutionProjectsAsync(
        string solution,
        CancellationToken cancellationToken
    )
    {
        string[] text = await File.ReadAllLinesAsync(path: solution, cancellationToken: cancellationToken);

        string? basePath = Path.GetDirectoryName(solution);

        if (string.IsNullOrEmpty(basePath))
        {
            Console.WriteLine($"Solution {solution} could not get base path");

            return [];
        }

        Console.WriteLine($"Solution base path: {basePath}");

        Console.WriteLine(value: "Looking for projects...");

        return [.. text.SelectMany(line => ProjectReferenceRegex.Matches(line).Select(ExtractProject))];

        SolutionProject ExtractProject(Match match)
        {
            string displayName = match.Groups[groupname: "DisplayName"].Value;
            string fileName = match.Groups[groupname: "FileName"].Value;

            Console.WriteLine($" * {displayName} = {fileName}");

            string fullPath = Path.Combine(path1: basePath, PathHelpers.ConvertToNative(fileName));
            Console.WriteLine($"    - {fullPath}");

            return new(FileName: fullPath, DisplayName: displayName);
        }
    }

    private static IReadOnlyList<ISolutionCheck> RegisteredSolutionChecks(IServiceProvider services)
    {
        return [.. services.GetServices<ISolutionCheck>()];
    }

    private static IReadOnlyList<IProjectCheck> RegisteredProjectChecks(IServiceProvider services)
    {
        return [.. services.GetServices<IProjectCheck>()];
    }
}
