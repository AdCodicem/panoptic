namespace Panoptic.ArchitectureTests;

/// <summary>A production project and the projects it references.</summary>
/// <param name="Name">The project's name, without extension.</param>
/// <param name="Kind">Its role, read from its path.</param>
/// <param name="Module">The module it belongs to, or <see langword="null"/> for a host or shared project.</param>
/// <param name="References">The names of the projects it references.</param>
public sealed record ProjectNode(string Name, ProjectKind Kind, string? Module, IReadOnlyList<string> References);
