using System.ComponentModel.DataAnnotations.Schema;

namespace API_Back_END.Infrastructure.Entities;

[NotMapped]
public abstract class ControlEdicionEntity
{
    public DateTime FechaInsercion { get; set; }
    public DateTime FechaModificacion { get; set; }
    public string UsuarioCreacion { get; set; } = string.Empty;
    public string UsuarioModificacion { get; set; } = string.Empty;
}
