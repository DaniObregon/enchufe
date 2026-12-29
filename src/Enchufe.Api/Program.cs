using System.Text.Json.Serialization;
using Enchufe.Api.Estaciones;
using Enchufe.Infrastructure;
using Enchufe.Infrastructure.Pagos;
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

    // Solo en desarrollo: crea o actualiza las tablas al arrancar.
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<EnchufeDbContext>().Database.MigrateAsync();
}

app.UseHttpsRedirection();

app.MapDefaultEndpoints();
app.MapEstaciones();

app.Run();
