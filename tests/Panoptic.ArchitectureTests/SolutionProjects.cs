using System.Xml.Linq;

namespace Panoptic.ArchitectureTests;

/// <summary>Reads the production projects of the repository from <c>src/</c>.</summary>
public static class SolutionProjects
{
    private const string ContractsSuffix = ".Contracts";

    /// <summary>Loads every project under <c>src/</c> with its project references.</summary>
    /// <returns>The production projects of the solution.</returns>
    public static IReadOnlyCollection<ProjectNode> Load()
    {
        var source = Path.Combine(FindRepositoryRoot(), "src");

        return
        [
            .. Directory
                .EnumerateFiles(source, "*.csproj", SearchOption.AllDirectories)
                .Select(path => Read(source, path)),
        ];
    }

    /// <summary>Classifies a project from its path relative to <c>src/</c>.</summary>
    /// <param name="relativePath">The path of the project file, relative to <c>src/</c>.</param>
    /// <returns>The project's role and, inside <c>Modules/</c>, its module.</returns>
    public static (ProjectKind Kind, string? Module) Classify(string relativePath)
    {
        ArgumentNullException.ThrowIfNull(relativePath);

        var segments = relativePath.Split('/', '\\');
        return segments switch
        {
            ["Modules", var module, var project, ..] when project.EndsWith(ContractsSuffix, StringComparison.Ordinal)
                => (ProjectKind.Contracts, module),
            ["Modules", var module, ..] => (ProjectKind.Implementation, module),
            ["Shared", ..] => (ProjectKind.Shared, null),
            _ => (ProjectKind.Host, null),
        };
    }

    private static ProjectNode Read(string source, string path)
    {
        var (kind, module) = Classify(Path.GetRelativePath(source, path));
        string[] references =
        [
            .. XDocument.Load(path)
                .Descendants("ProjectReference")
                .Select(reference => (string?)reference.Attribute("Include"))
                .OfType<string>()
                .Select(include => Path.GetFileNameWithoutExtension(include.Replace('\\', '/'))),
        ];

        return new ProjectNode(Path.GetFileNameWithoutExtension(path), kind, module, references);
    }

    internal static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Panoptic.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException($"Panoptic.slnx was not found above {AppContext.BaseDirectory}.");
    }
}
