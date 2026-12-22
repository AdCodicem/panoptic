namespace Panoptic.ArchitectureTests;

/// <summary>
/// The dependency rules of the modular monolith, on the project graph
/// (docs/adr/0011-solution-structure.md). A type can only be used through a
/// project reference, so a graph that follows the rules cannot reach another
/// module's internals.
/// </summary>
public static class ModuleBoundaries
{
    /// <summary>Lists every project reference the rules forbid.</summary>
    /// <param name="projects">The production projects of the solution.</param>
    /// <returns>One sentence per forbidden reference; empty when the graph follows the rules.</returns>
    public static IReadOnlyList<string> FindViolations(IReadOnlyCollection<ProjectNode> projects)
    {
        ArgumentNullException.ThrowIfNull(projects);

        var byName = projects.ToDictionary(project => project.Name, StringComparer.Ordinal);
        List<string> violations = [];

        foreach (var project in projects)
        {
            foreach (var reference in project.References)
            {
                if (!byName.TryGetValue(reference, out var target))
                {
                    violations.Add($"{project.Name} references {reference}, which is not a project under src/.");
                    continue;
                }

                if (Explain(project, target) is { } reason)
                {
                    violations.Add($"{project.Name} references {target.Name}: {reason}");
                }
            }
        }

        return violations;
    }

    private static string? Explain(ProjectNode source, ProjectNode target) => (source.Kind, target.Kind) switch
    {
        (ProjectKind.Host, _) => null,
        (_, ProjectKind.Host) => "only a host composes; nothing references one.",
        (_, ProjectKind.Shared) => null,
        (ProjectKind.Shared, _) => "shared code knows no module.",
        (_, ProjectKind.Contracts) => null,
        (ProjectKind.Contracts, ProjectKind.Implementation) => "a contract never exposes a module's internals.",
        (ProjectKind.Implementation, ProjectKind.Implementation) =>
            string.Equals(source.Module, target.Module, StringComparison.Ordinal)
                ? null
                : $"a module reaches another module through its Contracts project only (Panoptic.{target.Module}.Contracts).",
        _ => null,
    };
}
