using System.ComponentModel.DataAnnotations;
using API_Back_END.Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Back_END.Controllers;

public sealed class GuardarResultadoRequest
{
    [Required, StringLength(20)]
    public string Temporada { get; init; } = string.Empty;

    [Required, StringLength(200)]
    public string Competicion { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Grupo { get; init; }

    [Range(1, int.MaxValue)]
    public int TotalJornadas { get; init; }

    [Range(1, int.MaxValue)]
    public int Jornada { get; init; }

    public DateOnly Fecha { get; init; }

    [Required, StringLength(200)]
    public string Local { get; init; } = string.Empty;

    [Required, StringLength(200)]
    public string Visitante { get; init; } = string.Empty;

    public TimeOnly Hora { get; init; }

    [Required, StringLength(250)]
    public string Campo { get; init; } = string.Empty;

    [StringLength(20), RegularExpression(@"^\d{1,3}-\d{1,3}$")]
    public string? Resultado { get; init; }
}

public sealed class GuardarCompeticionResultadosRequest
{
    [Required, StringLength(20)]
    public string Temporada { get; init; } = string.Empty;
    [Required, StringLength(200)]
    public string Competicion { get; init; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int Grupo { get; init; }
    [Range(1, int.MaxValue)]
    public int TotalJornadas { get; init; }
    [Required, MinLength(1)]
    public List<GuardarJornadaResultadosRequest> Jornadas { get; init; } = [];
}

public sealed class GuardarJornadaResultadosRequest
{
    [Range(1, int.MaxValue)]
    public int Jornada { get; init; }
    public DateOnly Fecha { get; init; }
    [Required, MinLength(1)]
    public List<GuardarPartidoResultadosRequest> Partidos { get; init; } = [];
}

public sealed class GuardarPartidoResultadosRequest
{
    [Required, StringLength(200)]
    public string Local { get; init; } = string.Empty;
    [Required, StringLength(200)]
    public string Visitante { get; init; } = string.Empty;
    public TimeOnly Hora { get; init; }
    [Required, StringLength(250)]
    public string Campo { get; init; } = string.Empty;
    [StringLength(20), RegularExpression(@"^\d{1,3}-\d{1,3}$")]
    public string? Resultado { get; init; }
}

[ApiController]
[Authorize(Policy = Permisos.ResultadosLeer)]
[Route("api/[controller]")]
public sealed class ResultadosController(IResultadoService resultados) : ControllerBase
{
    [HttpGet("temporadas")]
    public async Task<ActionResult<IEnumerable<TemporadaResumen>>> GetTemporadas(
        CancellationToken cancellationToken) =>
        Ok(await resultados.ObtenerTemporadasAsync(cancellationToken));

    [HttpGet("arrow/partidos")]
    public async Task<ActionResult<PartidosArrowResumen>> GetPartidosArrow(
        CancellationToken cancellationToken) =>
        Ok(await resultados.ObtenerPartidosArrowAsync(cancellationToken));

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResultadoPartido>>> Get(
        [FromQuery] string? temporada,
        [FromQuery] string? competicion,
        [FromQuery] int? grupo,
        [FromQuery] int? jornada,
        CancellationToken cancellationToken) =>
        Ok(await resultados.ObtenerTodosAsync(temporada, competicion, grupo, jornada, cancellationToken));

    [HttpGet("competicion")]
    public async Task<ActionResult<GuardarCompeticionResultados>> GetCompeticion(
        [FromQuery] string temporada,
        [FromQuery] string competicion,
        [FromQuery] int grupo,
        CancellationToken cancellationToken)
    {
        var resultado = await resultados.ObtenerCompeticionAsync(
            temporada,
            competicion,
            grupo,
            cancellationToken);
        return resultado is null ? NotFound() : Ok(resultado);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResultadoPartido>> GetById(int id, CancellationToken cancellationToken)
    {
        var resultado = await resultados.ObtenerPorIdAsync(id, cancellationToken);
        return resultado is null ? NotFound() : Ok(resultado);
    }

    [Authorize(Roles = "administrador")]
    [HttpPost("importar")]
    public async Task<IActionResult> Importar(
        [FromBody] GuardarCompeticionResultadosRequest request,
        CancellationToken cancellationToken)
    {
        var solicitud = new GuardarCompeticionResultados(
            request.Temporada,
            request.Competicion,
            request.Grupo,
            request.TotalJornadas,
            request.Jornadas.Select(jornada => new GuardarJornadaResultado(
                jornada.Jornada,
                jornada.Fecha,
                jornada.Partidos.Select(partido => new GuardarPartidoResultado(
                    partido.Local,
                    partido.Visitante,
                    partido.Hora,
                    partido.Campo,
                    partido.Resultado)).ToList())).ToList());

        var operacion = await resultados.ImportarAsync(solicitud, cancellationToken);
        return operacion.Estado == ResultadoOperacionEstado.Correcto
            ? Ok(new { partidosImportados = operacion.Valor })
            : BadRequest(new { mensaje = operacion.Mensaje });
    }

    [Authorize(Roles = "administrador")]
    [HttpPost]
    public async Task<IActionResult> Post(
        [FromBody] GuardarResultadoRequest request,
        CancellationToken cancellationToken)
    {
        var operacion = await resultados.CrearAsync(Convertir(request), cancellationToken);
        return operacion.Estado == ResultadoOperacionEstado.Correcto
            ? CreatedAtAction(nameof(GetById), new { id = operacion.Valor!.Id }, operacion.Valor)
            : BadRequest(new { mensaje = operacion.Mensaje });
    }

    [Authorize(Roles = "administrador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(
        int id,
        [FromBody] GuardarResultadoRequest request,
        CancellationToken cancellationToken)
    {
        var operacion = await resultados.ActualizarAsync(id, Convertir(request), cancellationToken);
        return operacion.Estado switch
        {
            ResultadoOperacionEstado.Correcto => Ok(operacion.Valor),
            ResultadoOperacionEstado.NoEncontrado => NotFound(),
            _ => BadRequest(new { mensaje = operacion.Mensaje })
        };
    }

    [Authorize(Roles = "administrador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        await resultados.EliminarAsync(id, cancellationToken) ? NoContent() : NotFound();

    private static GuardarResultado Convertir(GuardarResultadoRequest request) => new(
        request.Temporada,
        request.Competicion,
        request.Grupo,
        request.TotalJornadas,
        request.Jornada,
        request.Fecha,
        request.Local,
        request.Visitante,
        request.Hora,
        request.Campo,
        request.Resultado);
}
