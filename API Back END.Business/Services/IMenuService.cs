namespace API_Back_END.Business.Services;

public interface IMenuService
{
    Task<IReadOnlyList<MenuItem>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SubmenuItem>?> ObtenerSubmenusAsync(string menuId, CancellationToken cancellationToken = default);
}
