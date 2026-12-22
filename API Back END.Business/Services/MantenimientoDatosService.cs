using System.Data;
using System.Globalization;
using API_Back_END.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace API_Back_END.Business.Services;

public sealed class MantenimientoDatosService(AppDbContext dbContext) : IMantenimientoDatosService
{
    private const string SqlResourceName =
        "API_Back_END.Infrastructure.Database.Eliminar-Datos-Con-Backup.sql";

    public async Task<string> BorrarDatosDeportivosAsync(CancellationToken cancellationToken = default)
    {
        var ensamblado = typeof(AppDbContext).Assembly;
        await using var stream = ensamblado.GetManifestResourceStream(SqlResourceName)
            ?? throw new InvalidOperationException($"No se encontro el recurso SQL {SqlResourceName}.");
        using var reader = new StreamReader(stream);
        var sql = await reader.ReadToEndAsync(cancellationToken);

        var prefijoBackup = $"BackupDatos_{DateTime.UtcNow.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)}_{Guid.NewGuid():N}";
        var parametros = new object[]
        {
            new SqlParameter("@ConfirmarBorrado", SqlDbType.Bit) { Value = true },
            new SqlParameter("@PrefijoBackup", SqlDbType.NVarChar, 128) { Value = prefijoBackup }
        };

        await dbContext.Database.ExecuteSqlRawAsync(sql, parametros, cancellationToken);
        return prefijoBackup;
    }
}
