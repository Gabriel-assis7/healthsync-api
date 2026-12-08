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

app.MapPatientEndpoints();

await app.RunAsync();
