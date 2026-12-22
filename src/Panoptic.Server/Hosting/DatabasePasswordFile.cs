using Npgsql;
using Panoptic.Organization;

namespace Panoptic.Server.Hosting;

/// <summary>
/// Lets a deployment keep the database password out of the environment: when
/// <c>Database:PasswordFile</c> names a file (a container secret, a mounted
/// volume), its content becomes the password of the connection string.
/// </summary>
internal static class DatabasePasswordFile
{
    /// <summary>The configuration key that names the file.</summary>
    public const string Key = "Database:PasswordFile";

    private const string ConnectionStringKey = $"ConnectionStrings:{OrganizationModule.ConnectionStringName}";

    public static void AddDatabasePasswordFile(this ConfigurationManager configuration)
    {
        if (configuration[Key] is not { Length: > 0 } path)
        {
            return;
        }

        if (!File.Exists(path))
        {
            throw new InvalidOperationException($"{Key} names '{path}', which does not exist.");
        }

        var password = File.ReadAllText(path).Trim();
        if (password.Length == 0)
        {
            throw new InvalidOperationException($"{Key} names '{path}', which is empty.");
        }

        var connectionString = new NpgsqlConnectionStringBuilder(configuration[ConnectionStringKey])
        {
            Password = password,
        };
        configuration.AddInMemoryCollection(
            [new KeyValuePair<string, string?>(ConnectionStringKey, connectionString.ConnectionString)]);
    }
}
