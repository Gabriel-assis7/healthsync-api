using BuildingBlocks.Logging;
using HealthSync.Doctors.Api.Endpoints;
using HealthSync.Doctors.Application;

using HealthSync.Doctors.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseHealthSyncSerilog();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDoctorsApplication();
builder.Services.AddSwaggerGen();
builder.AddDoctorsInfrastructure("DoctorsDb");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapDoctorEndpoints();

await app.RunAsync();
