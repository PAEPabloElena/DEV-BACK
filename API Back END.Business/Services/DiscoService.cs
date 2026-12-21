using API_Back_END.Infrastructure.Data;
using API_Back_END.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace API_Back_END.Business.Services;

public sealed class DiscoService(AppDbContext dbContext, IUsuarioActual usuarioActual) : IDiscoService
{
    public async Task<IReadOnlyList<Disco>> ObtenerTodosAsync(
        bool esAdministrador,
        int? usuarioId = null,
        CancellationToken cancellationToken = default)
    {
        var consulta = ConsultaVisible(esAdministrador);
        if (esAdministrador && usuarioId.HasValue)
            consulta = consulta.Where(disco => disco.UsuarioId == usuarioId.Value);

        var discos = await consulta.OrderBy(disco => disco.UsuarioId).ThenBy(disco => disco.Nombre)
            .ToListAsync(cancellationToken);
        return discos.Select(Mapear).ToList();
    }

    public async Task<Disco?> ObtenerPorIdAsync(int id, bool esAdministrador, CancellationToken cancellationToken = default)
    {
        var disco = await ConsultaVisible(esAdministrador)
            .FirstOrDefaultAsync(entidad => entidad.Id == id, cancellationToken);
        return disco is null ? null : Mapear(disco);
    }

    public async Task<Resultado<Disco>> CrearAsync(GuardarDisco solicitud, CancellationToken cancellationToken = default)
    {
        if (!DatosValidos(solicitud))
            return new(ResultadoEstado.DatosInvalidos, Mensaje: "Revisa los datos del disco.");
        var usuario = await dbContext.Usuarios.FirstOrDefaultAsync(
            entidad => entidad.Id == solicitud.UsuarioId, cancellationToken);
        if (usuario is null)
            return new(ResultadoEstado.DatosInvalidos, Mensaje: "El usuario indicado no existe.");

        var disco = new DiscoEntity();
        AplicarDatos(disco, solicitud);
        disco.Usuario = usuario;
        dbContext.Discos.Add(disco);
        await dbContext.SaveChangesAsync(cancellationToken);
        return new(ResultadoEstado.Correcto, Mapear(disco));
    }

    public async Task<Resultado<Disco>> ActualizarAsync(int id, GuardarDisco solicitud, CancellationToken cancellationToken = default)
    {
        if (!DatosValidos(solicitud))
            return new(ResultadoEstado.DatosInvalidos, Mensaje: "Revisa los datos del disco.");

        var disco = await dbContext.Discos.Include(entidad => entidad.Usuario)
            .FirstOrDefaultAsync(entidad => entidad.Id == id, cancellationToken);
        if (disco is null)
            return new(ResultadoEstado.NoEncontrado);
        var usuario = await dbContext.Usuarios.FirstOrDefaultAsync(
            entidad => entidad.Id == solicitud.UsuarioId, cancellationToken);
        if (usuario is null)
            return new(ResultadoEstado.DatosInvalidos, Mensaje: "El usuario indicado no existe.");

        AplicarDatos(disco, solicitud);
        disco.Usuario = usuario;
        await dbContext.SaveChangesAsync(cancellationToken);
        return new(ResultadoEstado.Correcto, Mapear(disco));
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        var disco = await dbContext.Discos.FirstOrDefaultAsync(entidad => entidad.Id == id, cancellationToken);
        if (disco is null)
            return false;
        dbContext.Discos.Remove(disco);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private IQueryable<DiscoEntity> ConsultaVisible(bool esAdministrador)
    {
        var consulta = dbContext.Discos.AsNoTracking().Include(disco => disco.Usuario).AsQueryable();
        return esAdministrador
            ? consulta
            : consulta.Where(disco => disco.Usuario.Email == usuarioActual.Nombre);
    }

    private static bool DatosValidos(GuardarDisco solicitud) =>
        solicitud.UsuarioId > 0 &&
        !string.IsNullOrWhiteSpace(solicitud.Nombre) && solicitud.Nombre.Trim().Length <= 150 &&
        !string.IsNullOrWhiteSpace(solicitud.Tipo) && solicitud.Tipo.Trim().Length <= 60 &&
        (solicitud.Marca is null || solicitud.Marca.Trim().Length <= 100) &&
        (solicitud.Modelo is null || solicitud.Modelo.Trim().Length <= 100) &&
        (solicitud.NumeroSerie is null || solicitud.NumeroSerie.Trim().Length <= 100) &&
        (solicitud.CapacidadGb is null || solicitud.CapacidadGb > 0);

    private static void AplicarDatos(DiscoEntity disco, GuardarDisco solicitud)
    {
        disco.UsuarioId = solicitud.UsuarioId;
        disco.Nombre = solicitud.Nombre.Trim();
        disco.Tipo = solicitud.Tipo.Trim();
        disco.Marca = NormalizarOpcional(solicitud.Marca);
        disco.Modelo = NormalizarOpcional(solicitud.Modelo);
        disco.NumeroSerie = NormalizarOpcional(solicitud.NumeroSerie);
        disco.CapacidadGb = solicitud.CapacidadGb;
    }

    private static string? NormalizarOpcional(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

    private static Disco Mapear(DiscoEntity disco) => new(
        disco.Id,
        disco.UsuarioId,
        disco.Usuario.Email,
        disco.Nombre,
        disco.Tipo,
        disco.Marca,
        disco.Modelo,
        disco.NumeroSerie,
        disco.CapacidadGb);
}
