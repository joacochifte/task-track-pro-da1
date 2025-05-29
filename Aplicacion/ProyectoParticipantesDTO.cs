namespace Aplicacion;

public class ProyectoParticipantesDTO
{
    public UsuarioDTO Administrador { get; set; }
    public List<UsuarioDTO> MiembrosDelProyecto { get; set; } = [];
}