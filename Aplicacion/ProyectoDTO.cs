namespace Aplicacion;

public class ProyectoDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public DateTime FechaInicio { get; set; }
    public List<UsuarioDTO> MiembrosDelProyecto { get; set; } = [];
    public List<TareaDTO> Tareas { get; } = [];
    public UsuarioDTO Administrador { get; set; }
    public UsuarioDTO? Lider { get; set; }
    public int DuracionEnHoras { get; set; } = 0;
}