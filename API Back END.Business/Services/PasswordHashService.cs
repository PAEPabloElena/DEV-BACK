using System.Security.Cryptography;

namespace API_Back_END.Business.Services;

internal static class LegacyPasswordHashService
{
    private const int IteracionesMaximas = 1_000_000;

    public static bool Verificar(string password, string almacenado)
    {
        var partes = almacenado.Split('$');
        if (partes.Length != 4 || partes[0] != "pbkdf2-sha256" ||
            !int.TryParse(partes[1], out var iteraciones) || iteraciones is < 100_000 or > IteracionesMaximas)
            return false;

        try
        {
            var salt = Convert.FromBase64String(partes[2]);
            var esperado = Convert.FromBase64String(partes[3]);
            if (salt.Length != 16 || esperado.Length != 32)
                return false;
            var calculado = Rfc2898DeriveBytes.Pbkdf2(password, salt, iteraciones, HashAlgorithmName.SHA256, esperado.Length);
            return CryptographicOperations.FixedTimeEquals(calculado, esperado);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
