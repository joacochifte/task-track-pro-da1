namespace DTO;

public class TareaAsignadosDTO
{
    public int Id { get; set; }
    public ICollection<RecursoTareaDTO> Recursos { get; set; } = [];
    public List<UsuarioDTO> UsuariosAsignados { get; set; } = [];
}