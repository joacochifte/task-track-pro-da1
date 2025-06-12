namespace DTO;

public class ProyectoParticipantesDTO
{
    public int Id { get; set; }
    public UsuarioDTO Administrador { get; set; }
    public List<UsuarioDTO> MiembrosDelProyecto { get; set; } = [];
}