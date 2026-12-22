namespace API_Back_END.Infrastructure.Entities;

public sealed class ClasificacionEntity : ControlEdicionEntity
{
    public int Id { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string SesionOk { get; set; } = string.Empty;
    public string CodigoCompeticion { get; set; } = string.Empty;
    public string CodigoGrupo { get; set; } = string.Empty;
    public int Jornada { get; set; }
    public string Competicion { get; set; } = string.Empty;
    public string Grupo { get; set; } = string.Empty;
    public string TipoCompeticion { get; set; } = string.Empty;
    public DateTime FechaJornada { get; set; }
    public string CodeEquipo { get; set; } = string.Empty;
    public int Posicion { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string UrlImagen { get; set; } = string.Empty;
    public int Jugados { get; set; }
    public int Ganados { get; set; }
    public int Perdidos { get; set; }
    public int Empatados { get; set; }
    public int Penaltis { get; set; }
    public int GolesFavor { get; set; }
    public int GolesContra { get; set; }
    public int JugadosCasa { get; set; }
    public int GanadosCasa { get; set; }
    public int EmpatadosCasa { get; set; }
    public int GanadosPenaltiCasa { get; set; }
    public int PerdidosCasa { get; set; }
    public int JugadosFuera { get; set; }
    public int GanadosFuera { get; set; }
    public int EmpatadosFuera { get; set; }
    public int GanadosPenaltiFuera { get; set; }
    public int PerdidosFuera { get; set; }
    public int Puntos { get; set; }
    public int PuntosSancion { get; set; }
    public int PuntosLocal { get; set; }
    public int PuntosVisitante { get; set; }
    public int MostrarCoeficiente { get; set; }
    public string Coeficiente { get; set; } = string.Empty;
    public string RachaJson { get; set; } = "[]";
    public string Host { get; set; } = string.Empty;
    public string PromocionesJson { get; set; } = "[]";
    public string Color { get; set; } = string.Empty;
    public string DatosJson { get; set; } = string.Empty;
}
