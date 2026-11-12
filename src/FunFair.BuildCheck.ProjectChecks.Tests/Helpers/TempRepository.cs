using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using FunFair.BuildCheck.Interfaces;
using FunFair.BuildCheck.Runner.Services;
using Xunit;

namespace FunFair.BuildCheck.ProjectChecks.Tests.Helpers;

internal sealed class TempRepository : IDisposable
{
    public TempRepository()
    {
        this.Root = Path.Combine(path1: Path.GetTempPath(), Guid.NewGuid().ToString(format: "N"));

        Directory.CreateDirectory(Path.Combine(path1: this.Root, path2: ".git"));
        Directory.CreateDirectory(this.ProjectFolder);
    }

    public string Root { get; }

    public string ProjectFolder => Path.Combine(path1: this.Root, path2: "src", path3: "Project");

    public void Dispose()
    {
        if (Directory.Exists(this.Root))
        {
            Directory.Delete(path: this.Root, recursive: true);
        }
    }

    public async ValueTask<string> WriteAsync(string relativePath, string content)
    {
        FileInfo file = new(Path.Combine(path1: this.Root, path2: relativePath));
        file.Directory?.Create();
        await File.WriteAllTextAsync(
            path: file.FullName,
            contents: content,
            cancellationToken: TestContext.Current.CancellationToken
        );

        return file.FullName;
    }

    public ProjectContext Project(string csproj)
    {
        XmlDocument doc = new();
        doc.LoadXml(csproj);

        return new(Name: "Test", Folder: this.ProjectFolder, CsProjXml: doc);
    }

    public static IProjectXmlLoader Loader()
    {
        return new ProjectXmlLoader();
    }
}
