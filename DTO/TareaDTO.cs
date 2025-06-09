using Dominio;

namespace DTO;

public class TareaDTO
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public int Duracion { get; set; }
    public float Holgura { get; set; }
    public int ComienzoMasTemprano { get; set; }
    public int ComienzoMasTardio { get; set; }
    public int FinMasTemprano { get; set; }
    public int FinMasTardio { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public DateTime FechaCompletada { get; set; }
    public bool Atrasada { get; set; }
    public ICollection<RecursoTareaDTO> Recursos { get; set; } = [];
    public List<SucesorDTO> Sucesores { get; set; } = [];
    public List<DependenciaDTO> Dependencias { get; set; } = [];
    public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;
    public List<UsuarioDTO> UsuariosAsignados { get; set; } = [];
    public int IdProyecto { get; set; }


    public TareaDTO()
    {
        
    }
    
    public TareaDTO(string titulo, string descripcion, DateTime fechaInicio, int duracion)
    {
        Titulo = titulo;
        Descripcion = descripcion;
        FechaInicio = fechaInicio;
        Duracion = duracion;
    }
    
    public static explicit operator TareaAsignadosDTO(TareaDTO tareaDto)
    {
        return new TareaAsignadosDTO
        {
            Id = tareaDto.Id,
            Recursos = tareaDto.Recursos,
            UsuariosAsignados = tareaDto.UsuariosAsignados
        };
    }
}