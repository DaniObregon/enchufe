using System.Text.Json.Serialization;
using Enchufe.Api.Stations;
using Enchufe.Infrastructure;
using Enchufe.Infrastructure.Payments;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<EnchufeDbContext>("enchufedb");
builder.Services.AddStripe();
builder.Services.AddOpenApi();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Development only: creates or updates the tables at startup.
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<EnchufeDbContext>().Database.MigrateAsync();
}

app.UseHttpsRedirection();

app.MapDefaultEndpoints();
app.MapStations();

app.Run();
