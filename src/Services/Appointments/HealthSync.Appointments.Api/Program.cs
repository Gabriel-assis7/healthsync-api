using BuildingBlocks.Logging;
using HealthSync.Appointments.Application;
using HealthSync.Appointments.Api.Endpoints;
using HealthSync.Appointments.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseHealthSyncSerilog();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAppointmentsApplication();
builder.AddAppointmentsInfrastructure("AppointmentsDb");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapAppointmentEndpoints();

await app.RunAsync();
