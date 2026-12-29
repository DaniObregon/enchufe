using Enchufe.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Enchufe.Api.Stations;

public static class StationsEndpoints
{
    public static void MapStations(this IEndpointRouteBuilder app)
    {
        var stations = app.MapGroup("/stations").WithTags("Stations");

        stations.MapGet("/", List);
        stations.MapGet("/{id:int}", Get);
    }

    private static async Task<Ok<List<StationSummary>>> List(EnchufeDbContext db, CancellationToken cancellationToken) =>
        TypedResults.Ok(await db.Stations
            .OrderBy(e => e.Name)
            .Select(StationSummary.FromStation)
            .ToListAsync(cancellationToken));

    private static async Task<Results<Ok<StationDetail>, NotFound>> Get(
        int id, EnchufeDbContext db, CancellationToken cancellationToken)
    {
        var station = await db.Stations
            .Where(e => e.Id == id)
            .Select(StationDetail.FromStation)
            .SingleOrDefaultAsync(cancellationToken);

        return station is null ? TypedResults.NotFound() : TypedResults.Ok(station);
    }
}
