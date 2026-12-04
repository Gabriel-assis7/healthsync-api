using BuildingBlocks.Logging;
using HealthSync.Patients.Api.Endpoints;
using HealthSync.Patients.Application;
using HealthSync.Patients.Infrastructure;
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseHealthSyncSerilog();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddPatientsApplication();
builder.AddPatientsInfrastructure("PatientsDb");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var logger = app.Services.GetRequiredService<ILogger<Program>>();

logger.LogTrace("Trace test");
logger.LogDebug("Debug test");
logger.LogInformation("Information test");
logger.LogWarning("Warning test");
logger.LogError("Error test");
logger.LogCritical("Critical test");

app.MapPatientEndpoints();

await app.RunAsync();
