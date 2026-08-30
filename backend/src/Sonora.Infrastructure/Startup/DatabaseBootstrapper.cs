using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using Sonora.Infrastructure.Persistence;
using StackExchange.Redis;

namespace Sonora.Infrastructure.Startup;

public static class DatabaseBootstrapper
{
    private const int LocalProbeTimeoutSeconds = 2;
    private const int ReadyWaitTimeoutSeconds = 60;
    private static readonly TimeSpan DockerCommandTimeout = TimeSpan.FromSeconds(120);

    public static IHost UseDatabaseBootstrapper(this IHost app)
    {
        ArgumentNullException.ThrowIfNull(app);
        RunAsync(app).GetAwaiter().GetResult();
        return app;
    }

    private static async Task RunAsync(IHost app)
    {
        var configuration = app.Services.GetRequiredService<IConfiguration>();
        var logger = app.Services.GetRequiredService<ILoggerFactory>()
            .CreateLogger(typeof(DatabaseBootstrapper).FullName!);
        var environment = app.Services.GetRequiredService<IHostEnvironment>();

        if (IsSkipBootstrap(configuration))
        {
            logger.LogInformation("Database bootstrap skipped because Database:SkipBootstrap is true.");
            return;
        }

        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Connection string 'Postgres' is not configured.");
        var redisConnectionString = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Connection string 'Redis' is not configured.");

        await EnsurePostgresAsync(connectionString, environment, logger).ConfigureAwait(false);
        await EnsureRedisAsync(redisConnectionString, environment, logger).ConfigureAwait(false);

        if (environment.IsDevelopment())
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<SonoraDbContext>();
            await db.Database.MigrateAsync().ConfigureAwait(false);
            logger.LogInformation("Applied pending EF Core migrations (Development).");
        }
    }

    private static bool IsSkipBootstrap(IConfiguration configuration) =>
        bool.TryParse(configuration["Database:SkipBootstrap"], out var skip) && skip;

    private static async Task EnsurePostgresAsync(
        string connectionString,
        IHostEnvironment environment,
        ILogger logger)
    {
        var (host, port, database) = ParsePostgresEndpoint(connectionString);
        var endpoint = $"{host}:{port}";
        var probeTimeout = TimeSpan.FromSeconds(LocalProbeTimeoutSeconds);

        if (await CanConnectToPostgresAsync(connectionString, probeTimeout).ConfigureAwait(false))
        {
            logger.LogInformation("Using locally installed PostgreSQL on {Endpoint}.", endpoint);
            return;
        }

        if (await CanTcpConnectAsync(host, port, probeTimeout).ConfigureAwait(false))
        {
            logger.LogWarning(
                "A server is listening on {Host}:{Port} but it is not the expected PostgreSQL database '{Database}'. Another project may already be using this port.",
                host,
                port,
                database);
        }

        if (!await IsDockerAvailableAsync().ConfigureAwait(false))
        {
            throw CreateUnavailableException(
                "PostgreSQL",
                endpoint,
                "Install PostgreSQL 16 locally (with pgvector) or install Docker Desktop / Docker Engine and run `docker compose up -d` from the repository root.");
        }

        await StartComposeServicesAsync(environment, logger, "postgres").ConfigureAwait(false);

        if (!await WaitUntilAsync(
                () => CanConnectToPostgresAsync(connectionString, probeTimeout),
                TimeSpan.FromSeconds(ReadyWaitTimeoutSeconds)).ConfigureAwait(false))
        {
            throw new InvalidOperationException(
                $"Docker is available but PostgreSQL did not accept connections on {endpoint} within {ReadyWaitTimeoutSeconds} seconds. Check `docker compose ps` and container logs for the postgres service.");
        }

        logger.LogInformation("Using Docker Compose PostgreSQL on {Endpoint}.", endpoint);
    }

    private static async Task EnsureRedisAsync(
        string connectionString,
        IHostEnvironment environment,
        ILogger logger)
    {
        var (host, port) = ParseRedisEndpoint(connectionString);
        var endpoint = $"{host}:{port}";
        var probeTimeout = TimeSpan.FromSeconds(LocalProbeTimeoutSeconds);

        if (await CanConnectToRedisAsync(host, port, probeTimeout).ConfigureAwait(false))
        {
            logger.LogInformation("Using locally installed Redis on {Endpoint}.", endpoint);
            return;
        }

        if (await CanTcpConnectAsync(host, port, probeTimeout).ConfigureAwait(false))
        {
            logger.LogWarning(
                "A server is listening on {Host}:{Port} but it is not the expected Redis instance. Another project may already be using this port.",
                host,
                port);
        }

        if (!await IsDockerAvailableAsync().ConfigureAwait(false))
        {
            throw CreateUnavailableException(
                "Redis",
                endpoint,
                "Install Redis locally or install Docker Desktop / Docker Engine and run `docker compose up -d` from the repository root.");
        }

        await StartComposeServicesAsync(environment, logger, "redis").ConfigureAwait(false);

        if (!await WaitUntilAsync(
                () => CanConnectToRedisAsync(host, port, probeTimeout),
                TimeSpan.FromSeconds(ReadyWaitTimeoutSeconds)).ConfigureAwait(false))
        {
            throw new InvalidOperationException(
                $"Docker is available but Redis did not accept connections on {endpoint} within {ReadyWaitTimeoutSeconds} seconds. Check `docker compose ps` and container logs for the redis service.");
        }

        logger.LogInformation("Using Docker Compose Redis on {Endpoint}.", endpoint);
    }

    private static (string Host, int Port, string? Database) ParsePostgresEndpoint(string connectionString)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        var host = string.IsNullOrWhiteSpace(builder.Host) ? "localhost" : builder.Host;
        var port = builder.Port > 0 ? builder.Port : 5432;
        return (host, port, builder.Database);
    }

    private static (string Host, int Port) ParseRedisEndpoint(string connectionString)
    {
        var options = ConfigurationOptions.Parse(connectionString);
        if (options.EndPoints.Count == 0)
        {
            return ("localhost", 6379);
        }

        return options.EndPoints[0] switch
        {
            DnsEndPoint dns => (dns.Host, dns.Port > 0 ? dns.Port : 6379),
            IPEndPoint ip => (ip.Address.ToString(), ip.Port > 0 ? ip.Port : 6379),
            _ => ("localhost", 6379)
        };
    }

    private static async Task<bool> CanConnectToPostgresAsync(string connectionString, TimeSpan timeout)
    {
        try
        {
            var builder = new NpgsqlConnectionStringBuilder(connectionString)
            {
                Timeout = Math.Max(1, (int)Math.Ceiling(timeout.TotalSeconds)),
                CommandTimeout = Math.Max(1, (int)Math.Ceiling(timeout.TotalSeconds))
            };

            await using var connection = new NpgsqlConnection(builder.ConnectionString);
            using var cts = new CancellationTokenSource(timeout);
            await connection.OpenAsync(cts.Token).ConfigureAwait(false);
            if (connection.State != System.Data.ConnectionState.Open)
            {
                return false;
            }

            var expected = builder.Database;
            if (string.IsNullOrWhiteSpace(expected))
            {
                return true;
            }

            await using var command = new NpgsqlCommand("select current_database()", connection);
            var current = Convert.ToString(await command.ExecuteScalarAsync(cts.Token).ConfigureAwait(false));
            return string.Equals(current, expected, StringComparison.Ordinal);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static async Task<bool> CanConnectToRedisAsync(string host, int port, TimeSpan timeout)
    {
        try
        {
            using var client = new TcpClient();
            using var cts = new CancellationTokenSource(timeout);
            await client.ConnectAsync(host, port, cts.Token).ConfigureAwait(false);
            if (!client.Connected)
            {
                return false;
            }

            var stream = client.GetStream();
            var ping = Encoding.ASCII.GetBytes("*1\r\n$4\r\nPING\r\n");
            await stream.WriteAsync(ping, cts.Token).ConfigureAwait(false);
            var buffer = new byte[64];
            var read = await stream.ReadAsync(buffer, cts.Token).ConfigureAwait(false);
            if (read <= 0)
            {
                return false;
            }

            var response = Encoding.ASCII.GetString(buffer, 0, read);
            return response.Contains("+PONG", StringComparison.Ordinal);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static async Task<bool> CanTcpConnectAsync(string host, int port, TimeSpan timeout)
    {
        try
        {
            using var client = new TcpClient();
            using var cts = new CancellationTokenSource(timeout);
            await client.ConnectAsync(host, port, cts.Token).ConfigureAwait(false);
            return client.Connected;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static async Task<bool> IsDockerAvailableAsync()
    {
        var info = await RunProcessAsync("docker", ["info"], workingDirectory: null, TimeSpan.FromSeconds(8))
            .ConfigureAwait(false);
        if (info.ExitCode == 0)
        {
            return true;
        }

        return IsDockerSocketOrPipePresent();
    }

    private static bool IsDockerSocketOrPipePresent()
    {
        if (OperatingSystem.IsWindows())
        {
            return File.Exists(@"\\.\pipe\docker_engine");
        }

        var userSocket = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".docker",
            "run",
            "docker.sock");

        return File.Exists("/var/run/docker.sock") || File.Exists(userSocket);
    }

    private static async Task StartComposeServicesAsync(
        IHostEnvironment environment,
        ILogger logger,
        params string[] services)
    {
        var composeFile = FindComposeFile(environment)
            ?? throw new InvalidOperationException(
                "Docker is available but docker-compose.yml was not found. Place it at the repository root (alongside the backend/ folder) and retry.");

        var composeDirectory = Path.GetDirectoryName(composeFile)!;
        logger.LogInformation("Starting Docker Compose service(s) {Services} from {ComposeFile}.", services, composeFile);

        var arguments = new List<string> { "compose", "-f", composeFile, "up", "-d" };
        arguments.AddRange(services);

        var result = await RunProcessAsync("docker", arguments, composeDirectory, DockerCommandTimeout)
            .ConfigureAwait(false);
        if (result.ExitCode == 0)
        {
            return;
        }

        var legacyArgs = new List<string> { "-f", composeFile, "up", "-d" };
        legacyArgs.AddRange(services);
        var legacy = await RunProcessAsync("docker-compose", legacyArgs, composeDirectory, DockerCommandTimeout)
            .ConfigureAwait(false);
        if (legacy.ExitCode == 0)
        {
            return;
        }

        throw new InvalidOperationException(
            "Docker is available but `docker compose up` failed. Install Docker Compose, then from the repository root run `docker compose up -d`."
            + Environment.NewLine
            + result.Output
            + Environment.NewLine
            + legacy.Output);
    }

    private static string? FindComposeFile(IHostEnvironment environment)
    {
        foreach (var start in new[] { environment.ContentRootPath, AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var directory = new DirectoryInfo(Path.GetFullPath(start));
            while (directory is not null)
            {
                var candidate = Path.Combine(directory.FullName, "docker-compose.yml");
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }
        }

        return null;
    }

    private static async Task<bool> WaitUntilAsync(Func<Task<bool>> probe, TimeSpan timeout)
    {
        var delay = TimeSpan.FromMilliseconds(250);
        var deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline)
        {
            if (await probe().ConfigureAwait(false))
            {
                return true;
            }

            var remaining = deadline - DateTime.UtcNow;
            if (remaining <= TimeSpan.Zero)
            {
                break;
            }

            await Task.Delay(remaining < delay ? remaining : delay).ConfigureAwait(false);
            var nextMs = Math.Min(delay.TotalMilliseconds * 2, 5_000);
            delay = TimeSpan.FromMilliseconds(nextMs);
        }

        return await probe().ConfigureAwait(false);
    }

    private static async Task<(int ExitCode, string Output)> RunProcessAsync(
        string fileName,
        IReadOnlyList<string> arguments,
        string? workingDirectory,
        TimeSpan timeout)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        if (!string.IsNullOrWhiteSpace(workingDirectory))
        {
            startInfo.WorkingDirectory = workingDirectory;
        }

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        try
        {
            using var process = new Process { StartInfo = startInfo };
            process.Start();
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            using var cts = new CancellationTokenSource(timeout);
            try
            {
                await process.WaitForExitAsync(cts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                TryKill(process);
                return (-1, $"{fileName} timed out after {timeout.TotalSeconds:0}s.");
            }

            var output = (await stdout.ConfigureAwait(false) + await stderr.ConfigureAwait(false)).Trim();
            return (process.ExitCode, output);
        }
        catch (Exception ex) when (ex is FileNotFoundException or Win32Exception)
        {
            return (-1, ex.Message);
        }
    }

    private static void TryKill(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (Exception)
        {
            // Best-effort teardown after a timeout.
        }
    }

    private static InvalidOperationException CreateUnavailableException(string product, string endpoint, string action) =>
        new(
            $"{product} is not reachable at {endpoint}, and Docker is not available. {action}");
}
