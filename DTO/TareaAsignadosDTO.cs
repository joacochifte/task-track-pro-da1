namespace DTO;

public class TareaAsignadosDTO
{
    public Dictionary<RecursoDTO, int> Recursos { get; set; } = new();
    public List<UsuarioDTO> UsuariosAsignados { get; set; } = [];
}