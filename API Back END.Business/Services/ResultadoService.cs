using System.Text.RegularExpressions;
using API_Back_END.Infrastructure.Data;
using API_Back_END.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_Back_END.Business.Services;

public sealed class ResultadoService(AppDbContext dbContext) : IResultadoService
{
    private static readonly Regex MarcadorValido = new(@"^\d{1,3}-\d{1,3}$", RegexOptions.Compiled);
    private const string EquipoArrow = "CDE ARROW SPORTS";

    public async Task<IReadOnlyList<TemporadaResumen>> ObtenerTemporadasAsync(
        CancellationToken cancellationToken = default) =>
        await dbContext.Temporadas
            .AsNoTracking()
            .OrderBy(item => item.Temporada)
            .ThenBy(item => item.Competicion)
            .ThenBy(item => item.Grupo)
            .Select(item => new TemporadaResumen(
                item.Id,
                item.Temporada,
                item.Competicion,
                item.Grupo,
                item.TotalJornadas))
            .ToListAsync(cancellationToken);

    public async Task<PartidosArrowResumen> ObtenerPartidosArrowAsync(
        CancellationToken cancellationToken = default)
    {
        var hoy = DateTime.Today;
        var partidos = await dbContext.Partidos
            .AsNoTracking()
            .Where(partido =>
                (partido.Local == EquipoArrow || partido.Visitante == EquipoArrow) &&
                ((partido.Resultado != null && partido.Resultado != "") ||
                 ((partido.Resultado == null || partido.Resultado == "") && partido.Jornada.Fecha >= hoy)))
            .Select(partido => new
            {
                partido.Id,
                Temporada = partido.Jornada.Temporada.Temporada,
                Competicion = partido.Jornada.Temporada.Competicion,
                Grupo = partido.Jornada.Temporada.Grupo,
                Jornada = partido.Jornada.Numero,
                Fecha = partido.Jornada.Fecha,
                partido.Local,
                partido.Visitante,
                partido.Hora,
                partido.Campo,
                partido.Resultado
            })
            .ToListAsync(cancellationToken);

        var partidosArrow = partidos.Select(partido => new PartidoArrow(
            partido.Id,
            partido.Temporada,
            partido.Competicion,
            partido.Grupo,
            partido.Jornada,
            DateOnly.FromDateTime(partido.Fecha),
            partido.Local,
            partido.Visitante,
            TimeOnly.FromTimeSpan(partido.Hora),
            partido.Campo,
            partido.Resultado)).ToList();

        var ultimoPartido = partidosArrow
            .Where(partido => !string.IsNullOrWhiteSpace(partido.Resultado))
            .OrderByDescending(partido => partido.Fecha)
            .ThenByDescending(partido => partido.Hora)
            .ThenByDescending(partido => partido.Id)
            .FirstOrDefault();
        var proximoPartido = partidosArrow
            .Where(partido => string.IsNullOrWhiteSpace(partido.Resultado))
            .OrderBy(partido => partido.Fecha)
            .ThenBy(partido => partido.Hora)
            .ThenBy(partido => partido.Id)
            .FirstOrDefault();

        return new PartidosArrowResumen(ultimoPartido, proximoPartido);
    }

    public async Task<IReadOnlyList<ResultadoPartido>> ObtenerTodosAsync(
        string? temporada,
        string? competicion,
        int? grupo,
        int? jornada,
        CancellationToken cancellationToken = default)
    {
        var consulta = dbContext.Resultados.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(temporada))
            consulta = consulta.Where(resultado => resultado.Temporada == temporada.Trim());
        if (!string.IsNullOrWhiteSpace(competicion))
            consulta = consulta.Where(resultado => resultado.Competicion == competicion.Trim());
        if (grupo.HasValue)
            consulta = consulta.Where(resultado => resultado.Grupo == grupo.Value);
        if (jornada.HasValue)
            consulta = consulta.Where(resultado => resultado.Jornada == jornada.Value);

        var entidades = await consulta
            .OrderBy(resultado => resultado.Temporada)
            .ThenBy(resultado => resultado.Competicion)
            .ThenBy(resultado => resultado.Grupo)
            .ThenBy(resultado => resultado.Jornada)
            .ThenBy(resultado => resultado.Hora)
            .ThenBy(resultado => resultado.Id)
            .ToListAsync(cancellationToken);
        return entidades.Select(Mapear).ToList();
    }

    public async Task<ResultadoPartido?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entidad = await dbContext.Resultados.AsNoTracking()
            .FirstOrDefaultAsync(resultado => resultado.Id == id, cancellationToken);
        return entidad is null ? null : Mapear(entidad);
    }

    public async Task<GuardarCompeticionResultados?> ObtenerCompeticionAsync(
        string temporada,
        string competicion,
        int grupo,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(temporada) ||
            string.IsNullOrWhiteSpace(competicion) ||
            grupo <= 0)
            return null;

        var entidad = await dbContext.Temporadas
            .AsNoTracking()
            .Include(temp => temp.Jornadas)
                .ThenInclude(jornada => jornada.Partidos)
            .FirstOrDefaultAsync(temp =>
                temp.Temporada == temporada.Trim() &&
                temp.Competicion == competicion.Trim() &&
                temp.Grupo == grupo,
                cancellationToken);

        if (entidad is null)
            return null;

        var jornadas = entidad.Jornadas
            .OrderBy(jornada => jornada.Numero)
            .Select(jornada => new GuardarJornadaResultado(
                jornada.Numero,
                DateOnly.FromDateTime(jornada.Fecha),
                jornada.Partidos
                    .OrderBy(partido => partido.Id)
                    .Select(partido => new GuardarPartidoResultado(
                        partido.Local,
                        partido.Visitante,
                        TimeOnly.FromTimeSpan(partido.Hora),
                        partido.Campo,
                        partido.Resultado))
                    .ToList()))
            .ToList();

        return new GuardarCompeticionResultados(
            entidad.Temporada,
            entidad.Competicion,
            entidad.Grupo,
            entidad.TotalJornadas,
            jornadas);
    }

    public async Task<ResultadoOperacion<int>> ImportarAsync(
        GuardarCompeticionResultados solicitud,
        CancellationToken cancellationToken = default)
    {
        if (!CompeticionValida(solicitud))
            return new(ResultadoOperacionEstado.DatosInvalidos, Mensaje: "Revisa los datos de la competición y sus partidos.");

        var temporada = await dbContext.Temporadas
            .Include(temp => temp.Jornadas)
                .ThenInclude(jornada => jornada.Partidos)
            .FirstOrDefaultAsync(temp =>
                temp.Temporada == solicitud.Temporada.Trim() &&
                temp.Competicion == solicitud.Competicion.Trim() &&
                temp.Grupo == solicitud.Grupo,
                cancellationToken);

        if (temporada is null)
        {
            temporada = new TemporadaEntity
            {
                Temporada = solicitud.Temporada.Trim(),
                Competicion = solicitud.Competicion.Trim(),
                Grupo = solicitud.Grupo
            };
            dbContext.Temporadas.Add(temporada);
        }
        temporada.TotalJornadas = solicitud.TotalJornadas;

        var numerosRecibidos = solicitud.Jornadas.Select(jornada => jornada.Jornada).ToHashSet();
        var jornadasEliminar = temporada.Jornadas
            .Where(jornada => !numerosRecibidos.Contains(jornada.Numero))
            .ToList();
        foreach (var jornadaEliminar in jornadasEliminar)
            dbContext.Jornadas.Remove(jornadaEliminar);

        var existentes = await dbContext.Resultados
            .Where(resultado => resultado.Temporada == solicitud.Temporada &&
                resultado.Competicion == solicitud.Competicion && resultado.Grupo == solicitud.Grupo)
            .ToListAsync(cancellationToken);

        var importados = 0;
        foreach (var jornada in solicitud.Jornadas)
        {
            var entidadJornada = temporada.Jornadas.FirstOrDefault(item => item.Numero == jornada.Jornada);
            if (entidadJornada is null)
            {
                entidadJornada = new JornadaEntity
                {
                    Numero = jornada.Jornada,
                    Temporada = temporada
                };
                dbContext.Jornadas.Add(entidadJornada);
                temporada.Jornadas.Add(entidadJornada);
            }
            entidadJornada.Fecha = jornada.Fecha.ToDateTime(TimeOnly.MinValue);

            var equiposRecibidosJornada = jornada.Partidos
                .Select(partido => (partido.Local.Trim(), partido.Visitante.Trim()))
                .ToHashSet();
            var partidosEliminar = entidadJornada.Partidos
                .Where(partido => !equiposRecibidosJornada.Contains((partido.Local, partido.Visitante)))
                .ToList();
            foreach (var partidoEliminar in partidosEliminar)
                dbContext.Partidos.Remove(partidoEliminar);

            foreach (var partido in jornada.Partidos)
            {
                var entidadPartido = entidadJornada.Partidos.FirstOrDefault(item =>
                    item.Local == partido.Local.Trim() &&
                    item.Visitante == partido.Visitante.Trim());
                if (entidadPartido is null)
                {
                    entidadPartido = new PartidoEntity
                    {
                        Jornada = entidadJornada,
                        Local = partido.Local.Trim()
                    };
                    dbContext.Partidos.Add(entidadPartido);
                    entidadJornada.Partidos.Add(entidadPartido);
                }
                entidadPartido.Visitante = partido.Visitante.Trim();
                entidadPartido.Hora = partido.Hora.ToTimeSpan();
                entidadPartido.Campo = partido.Campo.Trim();
                entidadPartido.Resultado = string.IsNullOrWhiteSpace(partido.Resultado) ? null : partido.Resultado.Trim();

                var entidadResultado = existentes.FirstOrDefault(resultado =>
                    resultado.Jornada == jornada.Jornada &&
                    resultado.Local == partido.Local.Trim() &&
                    resultado.Visitante == partido.Visitante.Trim());
                if (entidadResultado is null)
                {
                    entidadResultado = new ResultadoEntity();
                    dbContext.Resultados.Add(entidadResultado);
                    existentes.Add(entidadResultado);
                }

                AplicarDatos(entidadResultado, new GuardarResultado(
                    solicitud.Temporada,
                    solicitud.Competicion,
                    solicitud.Grupo,
                    solicitud.TotalJornadas,
                    jornada.Jornada,
                    jornada.Fecha,
                    partido.Local,
                    partido.Visitante,
                    partido.Hora,
                    partido.Campo,
                    partido.Resultado));
                importados++;
            }
        }

        var partidosRecibidos = solicitud.Jornadas
            .SelectMany(jornada => jornada.Partidos.Select(partido =>
                (jornada.Jornada, partido.Local.Trim(), partido.Visitante.Trim())))
            .ToHashSet();
        var resultadosEliminar = existentes
            .Where(resultado => !partidosRecibidos.Contains((
                resultado.Jornada,
                resultado.Local,
                resultado.Visitante)))
            .ToList();
        foreach (var resultadoEliminar in resultadosEliminar)
            dbContext.Resultados.Remove(resultadoEliminar);

        await dbContext.SaveChangesAsync(cancellationToken);
        return new(ResultadoOperacionEstado.Correcto, importados);
    }

    public async Task<ResultadoOperacion<ResultadoPartido>> CrearAsync(
        GuardarResultado solicitud,
        CancellationToken cancellationToken = default)
    {
        if (!DatosValidos(solicitud))
            return new(ResultadoOperacionEstado.DatosInvalidos, Mensaje: "Revisa los datos del partido.");

        var entidad = new ResultadoEntity();
        AplicarDatos(entidad, solicitud);
        dbContext.Resultados.Add(entidad);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new(ResultadoOperacionEstado.Correcto, Mapear(entidad));
    }

    public async Task<ResultadoOperacion<ResultadoPartido>> ActualizarAsync(
        int id,
        GuardarResultado solicitud,
        CancellationToken cancellationToken = default)
    {
        if (!DatosValidos(solicitud))
            return new(ResultadoOperacionEstado.DatosInvalidos, Mensaje: "Revisa los datos del partido.");

        var entidad = await dbContext.Resultados.FirstOrDefaultAsync(resultado => resultado.Id == id, cancellationToken);
        if (entidad is null)
            return new(ResultadoOperacionEstado.NoEncontrado);

        AplicarDatos(entidad, solicitud);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new(ResultadoOperacionEstado.Correcto, Mapear(entidad));
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        var entidad = await dbContext.Resultados.FirstOrDefaultAsync(resultado => resultado.Id == id, cancellationToken);
        if (entidad is null)
            return false;
        dbContext.Resultados.Remove(entidad);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static bool DatosValidos(GuardarResultado solicitud) =>
        !string.IsNullOrWhiteSpace(solicitud.Temporada) && solicitud.Temporada.Trim().Length <= 20 &&
        !string.IsNullOrWhiteSpace(solicitud.Competicion) && solicitud.Competicion.Trim().Length <= 200 &&
        solicitud.Grupo > 0 && solicitud.TotalJornadas > 0 &&
        solicitud.Jornada > 0 && solicitud.Jornada <= solicitud.TotalJornadas &&
        solicitud.Fecha != default &&
        !string.IsNullOrWhiteSpace(solicitud.Local) && solicitud.Local.Trim().Length <= 200 &&
        !string.IsNullOrWhiteSpace(solicitud.Visitante) && solicitud.Visitante.Trim().Length <= 200 &&
        solicitud.Local.Trim() != solicitud.Visitante.Trim() &&
        solicitud.Hora != default &&
        !string.IsNullOrWhiteSpace(solicitud.Campo) && solicitud.Campo.Trim().Length <= 250 &&
        (solicitud.Resultado is null ||
            (solicitud.Resultado.Length <= 20 && MarcadorValido.IsMatch(solicitud.Resultado.Trim())));

    private static bool CompeticionValida(GuardarCompeticionResultados solicitud)
    {
        if (string.IsNullOrWhiteSpace(solicitud.Temporada) || solicitud.Temporada.Trim().Length > 20 ||
            string.IsNullOrWhiteSpace(solicitud.Competicion) || solicitud.Competicion.Trim().Length > 200 ||
            solicitud.Grupo <= 0 || solicitud.TotalJornadas <= 0 || solicitud.Jornadas.Count == 0)
            return false;

        var numerosJornada = solicitud.Jornadas.Select(jornada => jornada.Jornada).ToList();
        if (numerosJornada.Count != numerosJornada.Distinct().Count())
            return false;

        var partidos = solicitud.Jornadas.SelectMany(jornada => jornada.Partidos).ToList();
        if (partidos.Count == 0 || partidos.Count > 1000)
            return false;

        if (solicitud.Jornadas.Any(jornada =>
        {
            var equipos = jornada.Partidos
                .Select(partido => (partido.Local.Trim(), partido.Visitante.Trim()))
                .ToList();
            return equipos.Count != equipos.Distinct().Count();
        }))
            return false;

        return solicitud.Jornadas.All(jornada =>
            jornada.Jornada > 0 && jornada.Jornada <= solicitud.TotalJornadas &&
            jornada.Fecha != default && jornada.Partidos.Count > 0 &&
            jornada.Partidos.All(partido => DatosValidos(new GuardarResultado(
                solicitud.Temporada,
                solicitud.Competicion,
                solicitud.Grupo,
                solicitud.TotalJornadas,
                jornada.Jornada,
                jornada.Fecha,
                partido.Local,
                partido.Visitante,
                partido.Hora,
                partido.Campo,
                partido.Resultado))));
    }

    private static void AplicarDatos(ResultadoEntity entidad, GuardarResultado solicitud)
    {
        entidad.Temporada = solicitud.Temporada.Trim();
        entidad.Competicion = solicitud.Competicion.Trim();
        entidad.Grupo = solicitud.Grupo;
        entidad.TotalJornadas = solicitud.TotalJornadas;
        entidad.Jornada = solicitud.Jornada;
        entidad.Fecha = solicitud.Fecha.ToDateTime(TimeOnly.MinValue);
        entidad.Local = solicitud.Local.Trim();
        entidad.Visitante = solicitud.Visitante.Trim();
        entidad.Hora = solicitud.Hora.ToTimeSpan();
        entidad.Campo = solicitud.Campo.Trim();
        entidad.Resultado = string.IsNullOrWhiteSpace(solicitud.Resultado) ? null : solicitud.Resultado.Trim();
    }

    private static ResultadoPartido Mapear(ResultadoEntity entidad) => new(
        entidad.Id,
        entidad.Temporada,
        entidad.Competicion,
        entidad.Grupo,
        entidad.TotalJornadas,
        entidad.Jornada,
        DateOnly.FromDateTime(entidad.Fecha),
        entidad.Local,
        entidad.Visitante,
        TimeOnly.FromTimeSpan(entidad.Hora),
        entidad.Campo,
        entidad.Resultado);
}
