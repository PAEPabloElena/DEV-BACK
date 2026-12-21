namespace API_Back_END.Business.Services;

public interface IRolesService
{
    Task<IReadOnlyList<Rol>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
}
