using System.Collections.Concurrent;

namespace API_Back_END.Security;

public sealed class LoginAttemptLimiter
{
    private const int MaxFallos = 5;
    private static readonly TimeSpan Ventana = TimeSpan.FromMinutes(15);
    private readonly ConcurrentDictionary<string, VentanaIntentos> _intentos = new(StringComparer.OrdinalIgnoreCase);
    private int _operaciones;

    public bool EstaBloqueada(string cuenta)
    {
        var clave = Normalizar(cuenta);
        if (!_intentos.TryGetValue(clave, out var ventana))
            return false;

        lock (ventana)
        {
            RenovarSiCaducada(ventana);
            return ventana.Fallos >= MaxFallos;
        }
    }

    public void RegistrarFallo(string cuenta)
    {
        var clave = Normalizar(cuenta);
        var ventana = _intentos.GetOrAdd(clave, _ => new VentanaIntentos(DateTimeOffset.UtcNow));
        lock (ventana)
        {
            RenovarSiCaducada(ventana);
            ventana.Fallos++;
        }
        LimpiarCaducadasOcasionalmente();
    }

    public void RegistrarExito(string cuenta) => _intentos.TryRemove(Normalizar(cuenta), out _);

    private static string Normalizar(string cuenta) => cuenta.Trim().ToUpperInvariant();

    private static void RenovarSiCaducada(VentanaIntentos ventana)
    {
        if (DateTimeOffset.UtcNow - ventana.Inicio < Ventana)
            return;
        ventana.Inicio = DateTimeOffset.UtcNow;
        ventana.Fallos = 0;
    }

    private void LimpiarCaducadasOcasionalmente()
    {
        if (Interlocked.Increment(ref _operaciones) % 128 != 0 || _intentos.Count < 1024)
            return;

        var limite = DateTimeOffset.UtcNow - Ventana;
        foreach (var (cuenta, ventana) in _intentos)
        {
            lock (ventana)
            {
                if (ventana.Inicio < limite)
                    _intentos.TryRemove(cuenta, out _);
            }
        }
    }

    private sealed class VentanaIntentos(DateTimeOffset inicio)
    {
        public DateTimeOffset Inicio { get; set; } = inicio;
        public int Fallos { get; set; }
    }
}
