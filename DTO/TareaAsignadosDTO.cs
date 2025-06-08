namespace DTO;

public class TareaAsignadosDTO
{
    public ICollection<RecursoTareaDTO> Recursos { get; set; } = [];
    public List<UsuarioDTO> UsuariosAsignados { get; set; } = [];
}