using System.Reflection;

namespace Panoptic.Server.Features.Version;

/// <summary>The version of the running server, as the release stamped it on the assembly.</summary>
/// <param name="Value">A semantic version, such as <c>0.3.1</c>; <c>0.0.0-dev</c> for a local build.</param>
internal sealed record ServerVersion(string Value)
{
    /// <summary>Reads the version of the server's own assembly.</summary>
    public static ServerVersion Current { get; } = FromAssembly(typeof(ServerVersion).Assembly);

    /// <summary>Reads an assembly's informational version, without the build metadata the SDK appends.</summary>
    public static ServerVersion FromAssembly(Assembly assembly)
    {
        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        return new ServerVersion(Parse(informational));
    }

    /// <summary>Drops the <c>+commit</c> build metadata of an informational version.</summary>
    public static string Parse(string? informationalVersion)
    {
        if (string.IsNullOrWhiteSpace(informationalVersion))
        {
            return "0.0.0-unknown";
        }

        var metadata = informationalVersion.IndexOf('+', StringComparison.Ordinal);
        return metadata < 0 ? informationalVersion : informationalVersion[..metadata];
    }
}
