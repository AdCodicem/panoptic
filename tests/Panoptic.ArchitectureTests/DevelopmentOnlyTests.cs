using System.Xml.Linq;

namespace Panoptic.ArchitectureTests;

/// <summary>
/// Aspire is a development tool: nothing that ships depends on it
/// (docs/adr/0014-local-development-with-aspire.md).
/// </summary>
public sealed class DevelopmentOnlyTests
{
    private const string AppHost = "Panoptic.AppHost";

    [Fact]
    public void Projects_that_ship_should_reference_neither_the_AppHost_nor_an_Aspire_package()
    {
        var source = Path.Combine(SolutionProjects.FindRepositoryRoot(), "src");
        var shipped = Directory
            .EnumerateFiles(source, "*.csproj", SearchOption.AllDirectories)
            .Where(path => Path.GetFileNameWithoutExtension(path) != AppHost)
            .ToList();

        var references = shipped.SelectMany(path => XDocument.Load(path)
            .Descendants()
            .Where(element => element.Name.LocalName is "ProjectReference" or "PackageReference")
            .Select(element => (Project: Path.GetFileNameWithoutExtension(path), Include: (string?)element.Attribute("Include") ?? string.Empty)));

        shipped.Should().NotBeEmpty();
        references.Should().NotContain(reference =>
            reference.Include.StartsWith("Aspire.", StringComparison.OrdinalIgnoreCase)
            || reference.Include.Contains(AppHost, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Server_should_not_load_an_Aspire_assembly()
    {
        var dependencies = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Panoptic.Server.deps.json"));

        dependencies.Should().Contain("Panoptic.ServiceDefaults").And.NotContain("Aspire.");
    }
}
