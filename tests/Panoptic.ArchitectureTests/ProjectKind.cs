namespace Panoptic.ArchitectureTests;

/// <summary>The role a production project plays in the modular monolith.</summary>
public enum ProjectKind
{
    /// <summary>A host: composes modules and runs (the server, later a worker).</summary>
    Host,

    /// <summary>Code shared by every module, under <c>src/Shared/</c>.</summary>
    Shared,

    /// <summary>The public contract of a module: <c>src/Modules/X/Panoptic.X.Contracts</c>.</summary>
    Contracts,

    /// <summary>The internals of a module: any other project under <c>src/Modules/X/</c>.</summary>
    Implementation,
}
