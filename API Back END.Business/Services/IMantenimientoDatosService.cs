namespace API_Back_END.Business.Services;

public interface IMantenimientoDatosService
{
    Task<string> BorrarDatosDeportivosAsync(CancellationToken cancellationToken = default);
}
