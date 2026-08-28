using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Pgvector.EntityFrameworkCore;

namespace Sonora.Infrastructure.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<SonoraDbContext>
{
    public SonoraDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Connection string 'Postgres' is not configured.");

        var options = new DbContextOptionsBuilder<SonoraDbContext>();
        options.UseNpgsql(connectionString, npgsql => npgsql.UseVector());
        return new SonoraDbContext(options.Options);
    }

    private static IConfiguration BuildConfiguration()
    {
        var current = Directory.GetCurrentDirectory();
        var candidates = new[]
        {
            current,
            Path.Combine(current, "src", "Sonora.Api"),
            Path.Combine(current, "..", "Sonora.Api"),
            Path.Combine(current, "backend", "src", "Sonora.Api")
        };

        var basePath = candidates.FirstOrDefault(path => File.Exists(Path.Combine(path, "appsettings.json")))
            ?? current;

        return new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
    }
}
