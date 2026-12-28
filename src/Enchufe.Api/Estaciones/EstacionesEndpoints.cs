using Enchufe.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Enchufe.Api.Estaciones;

public static class EstacionesEndpoints
{
    public static void MapEstaciones(this IEndpointRouteBuilder app)
    {
        var estaciones = app.MapGroup("/estaciones").WithTags("Estaciones");

        estaciones.MapGet("/", Listar);
        estaciones.MapGet("/{id:int}", Obtener);
    }

    private static async Task<Ok<List<EstacionResumen>>> Listar(EnchufeDbContext db, CancellationToken cancellationToken) =>
        TypedResults.Ok(await db.Estaciones
            .OrderBy(e => e.Nombre)
            .Select(EstacionResumen.DesdeEstacion)
            .ToListAsync(cancellationToken));

    private static async Task<Results<Ok<EstacionDetalle>, NotFound>> Obtener(
        int id, EnchufeDbContext db, CancellationToken cancellationToken)
    {
        var estacion = await db.Estaciones
            .Where(e => e.Id == id)
            .Select(EstacionDetalle.DesdeEstacion)
            .SingleOrDefaultAsync(cancellationToken);

        return estacion is null ? TypedResults.NotFound() : TypedResults.Ok(estacion);
    }
}
