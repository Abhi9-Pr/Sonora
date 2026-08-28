using Sonora.Infrastructure;
using Sonora.Infrastructure.Startup;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration);
var app = builder.Build();
app.UseDatabaseBootstrapper();
app.Run();
