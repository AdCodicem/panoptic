using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Panoptic.Server.IntegrationTests;

/// <summary>Hosts the real server in memory, with the settings a test overrides.</summary>
public sealed class PanopticServerFactory : WebApplicationFactory<Program>
{
    /// <summary>Gets or sets the database the server uses; none by default.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>Gets or sets the file holding the database password; none by default.</summary>
    public string? DatabasePasswordFile { get; set; }

    /// <summary>Gets or sets the folder served as the web interface; none by default.</summary>
    public string? WebRoot { get; set; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.UseEnvironment("Production");
        builder.UseSetting("ConnectionStrings:panoptic", ConnectionString ?? "Host=database.invalid;Timeout=1");
        if (DatabasePasswordFile is not null)
        {
            builder.UseSetting("Database:PasswordFile", DatabasePasswordFile);
        }

        if (WebRoot is not null)
        {
            builder.UseWebRoot(WebRoot);
        }
    }
}
