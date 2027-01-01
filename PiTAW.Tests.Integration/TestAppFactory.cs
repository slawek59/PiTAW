using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using PiTAW.Core.Domain;
using PiTAW.Core.Repositories;

namespace PiTAW.Tests.Integration;

// Starts the app with its own in-memory database, so tests never touch pitaw.db
public class TestAppFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString = $"Data Source={Guid.NewGuid()};Mode=Memory;Cache=Shared";
    private readonly SqliteConnection _connection;

    public TestAppFactory()
    {
        // The in-memory database exists as long as one connection is open
        _connection = new SqliteConnection(_connectionString);
        _connection.Open();
    }

    // Puts an item straight into the database
    public async Task SaveAsync(MediaItem item)
    {
        using var scope = Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IMediaRepository>();
        await repository.AddAsync(item);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Default", _connectionString);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
