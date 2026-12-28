using System.Linq.Expressions;
using Enchufe.Domain;

namespace Enchufe.Api.Estaciones;

public record EstacionResumen(
    int Id, string Nombre, string Direccion, double Latitud, double Longitud, int CargadoresLibres, int CargadoresTotales)
{
    internal static readonly Expression<Func<Estacion, EstacionResumen>> DesdeEstacion = e => new EstacionResumen(
        e.Id, e.Nombre, e.Direccion, e.Latitud, e.Longitud,
        e.Cargadores.Count(c => c.Estado == EstadoCargador.Libre),
        e.Cargadores.Count);
}

public record EstacionDetalle(
    int Id, string Nombre, string Direccion, double Latitud, double Longitud, IEnumerable<CargadorRespuesta> Cargadores)
{
    internal static readonly Expression<Func<Estacion, EstacionDetalle>> DesdeEstacion = e => new EstacionDetalle(
        e.Id, e.Nombre, e.Direccion, e.Latitud, e.Longitud,
        e.Cargadores
            .OrderBy(c => c.Nombre)
            .Select(c => new CargadorRespuesta(c.Id, c.Nombre, c.PotenciaKw, c.CentimosPorKwh, c.Estado))
            .ToList());
}

public record CargadorRespuesta(int Id, string Nombre, decimal PotenciaKw, long CentimosPorKwh, EstadoCargador Estado);
