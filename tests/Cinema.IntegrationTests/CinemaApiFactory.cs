using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Cinema.IntegrationTests;

public sealed class CinemaApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("CINEMA_TEST_CONNECTION_STRING")
            ?? throw new InvalidOperationException(
                "Configure the environment variable CINEMA_TEST_CONNECTION_STRING with the connection string for the test database.");

        builder.UseSetting("ConnectionStrings:DefaultConnection", connectionString);
    }
}