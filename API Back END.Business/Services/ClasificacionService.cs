using System.Globalization;
using System.Text.Json;
using API_Back_END.Infrastructure.Data;
using API_Back_END.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_Back_END.Business.Services;

public sealed class ClasificacionService(AppDbContext dbContext) : IClasificacionService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<ClasificacionMetadato>> ObtenerMetadatosAsync(
        CancellationToken cancellationToken = default)
    {
        var entidades = await dbContext.Clasificaciones
            .AsNoTracking()
            .GroupBy(item => new
            {
                item.CodigoCompeticion,
                item.CodigoGrupo,
                item.Jornada,
                item.Competicion,
                item.Grupo,
                item.FechaJornada
            })
            .Select(grupo => new
            {
                Id = grupo.Min(item => item.Id),
                grupo.Key.CodigoCompeticion,
                grupo.Key.CodigoGrupo,
                grupo.Key.Jornada,
                grupo.Key.Competicion,
                grupo.Key.Grupo,
                grupo.Key.FechaJornada
            })
            .OrderBy(item => item.CodigoCompeticion)
            .ThenBy(item => item.CodigoGrupo)
            .ThenBy(item => item.Jornada)
            .ToListAsync(cancellationToken);

        return entidades.Select(item => new ClasificacionMetadato(
            item.Id,
            item.CodigoCompeticion,
            item.CodigoGrupo,
            item.Jornada,
            item.Competicion,
            item.Grupo,
            DateOnly.FromDateTime(item.FechaJornada))).ToList();
    }

    public async Task<IReadOnlyList<ClasificacionRegistro>> ObtenerTodasAsync(
        string? codigoCompeticion,
        string? codigoGrupo,
        int? jornada,
        CancellationToken cancellationToken = default)
    {
        var consulta = dbContext.Clasificaciones.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(codigoCompeticion))
            consulta = consulta.Where(item => item.CodigoCompeticion == codigoCompeticion.Trim());
        if (!string.IsNullOrWhiteSpace(codigoGrupo))
            consulta = consulta.Where(item => item.CodigoGrupo == codigoGrupo.Trim());
        if (jornada.HasValue)
            consulta = consulta.Where(item => item.Jornada == jornada.Value);

        var entidades = await consulta
            .OrderBy(item => item.CodigoCompeticion)
            .ThenBy(item => item.CodigoGrupo)
            .ThenBy(item => item.Jornada)
            .ThenBy(item => item.Posicion)
            .ToListAsync(cancellationToken);
        return entidades.Select(Mapear).ToList();
    }

    public async Task<ClasificacionRegistro?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entidad = await dbContext.Clasificaciones.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        return entidad is null ? null : Mapear(entidad);
    }

    public async Task<ResultadoOperacion<IReadOnlyList<ClasificacionRegistro>>> ImportarAsync(
        string datosJson,
        CancellationToken cancellationToken = default)
    {
        if (!IntentarLeer(datosJson, out var datos))
            return new(ResultadoOperacionEstado.DatosInvalidos,
                Mensaje: "El JSON debe incluir los metadatos y un array clasificacion valido.");

        var existentes = await dbContext.Clasificaciones
            .Where(item =>
                item.CodigoCompeticion == datos.CodigoCompeticion &&
                item.CodigoGrupo == datos.CodigoGrupo &&
                item.Jornada == datos.Jornada)
            .ToListAsync(cancellationToken);
        dbContext.Clasificaciones.RemoveRange(existentes);

        foreach (var fila in datos.Clasificacion)
            dbContext.Clasificaciones.Add(Aplicar(datos, fila));

        await dbContext.SaveChangesAsync(cancellationToken);
        return new(ResultadoOperacionEstado.Correcto,
            await ObtenerTodasAsync(datos.CodigoCompeticion, datos.CodigoGrupo, datos.Jornada, cancellationToken));
    }

    public async Task<ResultadoOperacion<IReadOnlyList<ClasificacionRegistro>>> ActualizarAsync(
        int id,
        string datosJson,
        CancellationToken cancellationToken = default)
    {
        var actual = await dbContext.Clasificaciones.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (actual is null)
            return new(ResultadoOperacionEstado.NoEncontrado);

        return await ImportarAsync(datosJson, cancellationToken);
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        var entidad = await dbContext.Clasificaciones.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (entidad is null)
            return false;
        dbContext.Clasificaciones.Remove(entidad);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static bool IntentarLeer(string datosJson, out DatosClasificacion datos)
    {
        datos = default!;
        try
        {
            using var documento = JsonDocument.Parse(datosJson);
            var raiz = documento.RootElement;
            if (raiz.ValueKind != JsonValueKind.Object ||
                !LeerTexto(raiz, "estado", out var estado) ||
                !LeerTexto(raiz, "sesion_ok", out var sesionOk) ||
                !LeerTexto(raiz, "competicion", out var competicion) ||
                !LeerTexto(raiz, "codigo_competicion", out var codigoCompeticion) ||
                !LeerTexto(raiz, "grupo", out var grupo) ||
                !LeerTexto(raiz, "codigo_grupo", out var codigoGrupo) ||
                !LeerTexto(raiz, "tipo_competicion", out var tipoCompeticion) ||
                !LeerEntero(raiz, "jornada", out var jornada) ||
                !LeerFecha(raiz, "fecha_jornada", out var fecha) ||
                !raiz.TryGetProperty("clasificacion", out var clasificacion) ||
                clasificacion.ValueKind != JsonValueKind.Array ||
                clasificacion.GetArrayLength() == 0)
                return false;

            if (!raiz.TryGetProperty("promociones", out var promociones))
                promociones = JsonSerializer.SerializeToElement(Array.Empty<object>(), JsonOptions);
            var host = raiz.TryGetProperty("host", out var hostElement)
                ? hostElement.ValueKind == JsonValueKind.String ? hostElement.GetString() ?? string.Empty : string.Empty
                : string.Empty;

            var filas = new List<FilaClasificacion>();
            foreach (var fila in clasificacion.EnumerateArray())
            {
                if (fila.ValueKind != JsonValueKind.Object ||
                    !LeerTexto(fila, "codequipo", out var codeEquipo) ||
                    !LeerTexto(fila, "nombre", out var nombre) ||
                    !LeerEntero(fila, "posicion", out var posicion))
                    return false;

                filas.Add(new FilaClasificacion(
                    LeerTexto(fila, "color", out var color) ? color : string.Empty,
                    posicion,
                    LeerTexto(fila, "url_img", out var urlImagen) ? urlImagen : string.Empty,
                    codeEquipo,
                    nombre,
                    LeerEntero(fila, "jugados", out var jugados) ? jugados : 0,
                    LeerEntero(fila, "ganados", out var ganados) ? ganados : 0,
                    LeerEntero(fila, "perdidos", out var perdidos) ? perdidos : 0,
                    LeerEntero(fila, "empatados", out var empatados) ? empatados : 0,
                    LeerEntero(fila, "penaltis", out var penaltis) ? penaltis : 0,
                    LeerEntero(fila, "goles_a_favor", out var golesFavor) ? golesFavor : 0,
                    LeerEntero(fila, "goles_en_contra", out var golesContra) ? golesContra : 0,
                    LeerEntero(fila, "jugados_casa", out var jugadosCasa) ? jugadosCasa : 0,
                    LeerEntero(fila, "ganados_casa", out var ganadosCasa) ? ganadosCasa : 0,
                    LeerEntero(fila, "empatados_casa", out var empatadosCasa) ? empatadosCasa : 0,
                    LeerEntero(fila, "ganados_penalti_casa", out var ganadosPenaltiCasa) ? ganadosPenaltiCasa : 0,
                    LeerEntero(fila, "perdidos_casa", out var perdidosCasa) ? perdidosCasa : 0,
                    LeerEntero(fila, "jugados_fuera", out var jugadosFuera) ? jugadosFuera : 0,
                    LeerEntero(fila, "ganados_fuera", out var ganadosFuera) ? ganadosFuera : 0,
                    LeerEntero(fila, "empatados_fuera", out var empatadosFuera) ? empatadosFuera : 0,
                    LeerEntero(fila, "ganados_penalti_fuera", out var ganadosPenaltiFuera) ? ganadosPenaltiFuera : 0,
                    LeerEntero(fila, "perdidos_fuera", out var perdidosFuera) ? perdidosFuera : 0,
                    LeerEntero(fila, "puntos", out var puntos) ? puntos : 0,
                    LeerEntero(fila, "puntos_sancion", out var puntosSancion) ? puntosSancion : 0,
                    LeerEntero(fila, "puntos_local", out var puntosLocal) ? puntosLocal : 0,
                    LeerEntero(fila, "puntos_visitante", out var puntosVisitante) ? puntosVisitante : 0,
                    LeerEntero(fila, "mostrar_coeficiente", out var mostrarCoeficiente) ? mostrarCoeficiente : 0,
                    LeerTexto(fila, "coeficiente", out var coeficiente) ? coeficiente : string.Empty,
                    fila.TryGetProperty("racha_partidos", out var racha)
                        ? JsonSerializer.Serialize(racha, JsonOptions)
                        : "[]",
                    JsonSerializer.Serialize(fila, JsonOptions)));
            }

            datos = new DatosClasificacion(
                estado,
                sesionOk,
                competicion,
                codigoCompeticion,
                grupo,
                codigoGrupo,
                tipoCompeticion,
                jornada,
                fecha,
                host,
                JsonSerializer.Serialize(promociones, JsonOptions),
                filas);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static bool LeerTexto(JsonElement objeto, string nombre, out string valor)
    {
        valor = string.Empty;
        if (!objeto.TryGetProperty(nombre, out var propiedad))
            return false;
        valor = propiedad.ValueKind switch
        {
            JsonValueKind.String => propiedad.GetString() ?? string.Empty,
            JsonValueKind.Number => propiedad.GetRawText(),
            _ => string.Empty
        };
        valor = valor.Trim();
        return valor.Length > 0;
    }

    private static bool LeerEntero(JsonElement objeto, string nombre, out int valor)
    {
        valor = 0;
        if (!objeto.TryGetProperty(nombre, out var propiedad))
            return false;
        if (propiedad.ValueKind == JsonValueKind.String)
            return int.TryParse(propiedad.GetString(), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out valor);
        return propiedad.ValueKind == JsonValueKind.Number &&
            propiedad.TryGetInt32(out valor);
    }

    private static bool LeerFecha(JsonElement objeto, string nombre, out DateOnly fecha)
    {
        fecha = default;
        return LeerTexto(objeto, nombre, out var valor) &&
            DateOnly.TryParseExact(valor, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha);
    }

    private static ClasificacionEntity Aplicar(DatosClasificacion datos, FilaClasificacion fila) =>
        new()
        {
            Estado = datos.Estado,
            SesionOk = datos.SesionOk,
            CodigoCompeticion = datos.CodigoCompeticion,
            CodigoGrupo = datos.CodigoGrupo,
            Jornada = datos.Jornada,
            Competicion = datos.Competicion,
            Grupo = datos.Grupo,
            TipoCompeticion = datos.TipoCompeticion,
            FechaJornada = datos.FechaJornada.ToDateTime(TimeOnly.MinValue),
            CodeEquipo = fila.CodeEquipo,
            Posicion = fila.Posicion,
            Nombre = fila.Nombre,
            UrlImagen = fila.UrlImagen,
            Color = fila.Color,
            Jugados = fila.Jugados,
            Ganados = fila.Ganados,
            Perdidos = fila.Perdidos,
            Empatados = fila.Empatados,
            Penaltis = fila.Penaltis,
            GolesFavor = fila.GolesFavor,
            GolesContra = fila.GolesContra,
            JugadosCasa = fila.JugadosCasa,
            GanadosCasa = fila.GanadosCasa,
            EmpatadosCasa = fila.EmpatadosCasa,
            GanadosPenaltiCasa = fila.GanadosPenaltiCasa,
            PerdidosCasa = fila.PerdidosCasa,
            JugadosFuera = fila.JugadosFuera,
            GanadosFuera = fila.GanadosFuera,
            EmpatadosFuera = fila.EmpatadosFuera,
            GanadosPenaltiFuera = fila.GanadosPenaltiFuera,
            PerdidosFuera = fila.PerdidosFuera,
            Puntos = fila.Puntos,
            PuntosSancion = fila.PuntosSancion,
            PuntosLocal = fila.PuntosLocal,
            PuntosVisitante = fila.PuntosVisitante,
            MostrarCoeficiente = fila.MostrarCoeficiente,
            Coeficiente = fila.Coeficiente,
            RachaJson = fila.RachaJson,
            Host = datos.Host,
            PromocionesJson = datos.PromocionesJson,
            DatosJson = fila.DatosJson
        };

    private static ClasificacionRegistro Mapear(ClasificacionEntity entidad) => new(
        entidad.Id,
        entidad.Estado,
        entidad.SesionOk,
        entidad.Competicion,
        entidad.CodigoCompeticion,
        entidad.Grupo,
        entidad.CodigoGrupo,
        entidad.TipoCompeticion,
        entidad.Jornada,
        DateOnly.FromDateTime(entidad.FechaJornada),
        entidad.Color,
        entidad.Posicion,
        entidad.UrlImagen,
        entidad.CodeEquipo,
        entidad.Nombre,
        entidad.Jugados,
        entidad.Ganados,
        entidad.Perdidos,
        entidad.Empatados,
        entidad.Penaltis,
        entidad.GolesFavor,
        entidad.GolesContra,
        entidad.JugadosCasa,
        entidad.GanadosCasa,
        entidad.EmpatadosCasa,
        entidad.GanadosPenaltiCasa,
        entidad.PerdidosCasa,
        entidad.JugadosFuera,
        entidad.GanadosFuera,
        entidad.EmpatadosFuera,
        entidad.GanadosPenaltiFuera,
        entidad.PerdidosFuera,
        entidad.Puntos,
        entidad.PuntosSancion,
        entidad.PuntosLocal,
        entidad.PuntosVisitante,
        entidad.MostrarCoeficiente,
        entidad.Coeficiente,
        entidad.RachaJson,
        entidad.Host,
        entidad.PromocionesJson);

    private sealed record DatosClasificacion(
        string Estado,
        string SesionOk,
        string Competicion,
        string CodigoCompeticion,
        string Grupo,
        string CodigoGrupo,
        string TipoCompeticion,
        int Jornada,
        DateOnly FechaJornada,
        string Host,
        string PromocionesJson,
        IReadOnlyList<FilaClasificacion> Clasificacion);

    private sealed record FilaClasificacion(
        string Color,
        int Posicion,
        string UrlImagen,
        string CodeEquipo,
        string Nombre,
        int Jugados,
        int Ganados,
        int Perdidos,
        int Empatados,
        int Penaltis,
        int GolesFavor,
        int GolesContra,
        int JugadosCasa,
        int GanadosCasa,
        int EmpatadosCasa,
        int GanadosPenaltiCasa,
        int PerdidosCasa,
        int JugadosFuera,
        int GanadosFuera,
        int EmpatadosFuera,
        int GanadosPenaltiFuera,
        int PerdidosFuera,
        int Puntos,
        int PuntosSancion,
        int PuntosLocal,
        int PuntosVisitante,
        int MostrarCoeficiente,
        string Coeficiente,
        string RachaJson,
        string DatosJson);
}
