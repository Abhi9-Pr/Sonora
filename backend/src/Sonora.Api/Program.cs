using Serilog;
using Serilog.Formatting.Compact;
using Sonora.Api.Endpoints;
using Sonora.Api.Hosting;
using Sonora.Api.Http;
using Sonora.Api.Logging;
using Sonora.Application;
using Sonora.Infrastructure;
using Sonora.Infrastructure.Startup;
using Sonora.Sources;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) =>
    {
        configuration
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .Enrich.With(new TraceIdEnricher())
            .ReadFrom.Services(services);

        if (context.HostingEnvironment.IsProduction())
        {
            configuration.WriteTo.Console(new RenderedCompactJsonFormatter());
        }
        else
        {
            configuration.WriteTo.Console();
        }
    });

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddSources(builder.Configuration);
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddSonoraCors(builder.Environment, builder.Configuration);

    if (builder.Environment.IsDevelopment())
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
    }

    var app = builder.Build();

    app.UseExceptionHandler();
    app.Use(async (context, next) =>
    {
        using (Serilog.Context.LogContext.PushProperty(TraceIdEnricher.PropertyName, context.TraceIdentifier))
        {
            await next();
        }
    });
    app.UseSerilogRequestLogging(options =>
    {
        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set(TraceIdEnricher.PropertyName, httpContext.TraceIdentifier);
        };
    });
    app.UseCors(CorsExtensions.PolicyName);

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseDatabaseBootstrapper();
    app.MapEndpointGroups();
    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Host terminated unexpectedly.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
