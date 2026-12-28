using Enchufe.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<EnchufeDbContext>("enchufedb");
builder.Services.AddOpenApi();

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

app.Run();
